using BitFaster.Caching.Lru;
using MusicService.SharedKernel.Repos;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace MusicService.Music.Infrastructure.File
{
    /// <summary>
    /// Каталог, хранящий элементы в бинарном файле.
    /// </summary>
    /// <remarks>
    /// <b>Формат файла:</b>
    /// <code>
    /// [ 8 байт: long Count ]
    /// [ 4 байта: int Size1 ][ Size1 байт: UTF-8 String1 ]
    /// [ 4 байта: int Size2 ][ Size2 байт: UTF-8 String2 ]
    /// ...
    /// </code>
    /// Первые 8 байт хранят общее количество элементов. Каждый элемент предваряется
    /// 4-байтовым целым числом (длина строки в байтах), за которым следуют сами байты строки в UTF-8.
    /// </remarks>
    /// <typeparam name="T">Тип элемента справочника.</typeparam>
    /// <param name="filePath">Путь к файлу.</param>
    /// <param name="parse">Парсер: массив байтов → <typeparamref name="T"/>.</param>
    /// <param name="format">Форматтер: <typeparamref name="T"/> → массив байтов.</param>
    /// <param name="comparer">Компаратор уникальности элементов.</param>
    /// <param name="lruCapacity">
    /// Ёмкость LRU-кэша распарсенных элементов. По умолчанию 256 — с запасом 
    /// покрывает типичные справочники (жанры, типы, коды языков). Должна быть &gt; 3.
    /// </param>
    /// <exception cref="FileNotFoundException">Если файл не существует.</exception>
    /// <exception cref="ArgumentNullException">Возникает, если <paramref name="filePath"/>, <paramref name="parse"/> или <paramref name="format"/> равны <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Если <paramref name="lruCapacity"/> меньше 3.</exception>
    /// <exception cref="ArgumentException">Возникает, если <paramref name="filePath"/> — пустая строка или строка из пробельных символов, либо содержит недопустимые символы пути (см. <see cref="Path.GetInvalidPathChars"/>).</exception>
    internal sealed class FileCatalog<T>(
        string filePath,
        Func<byte[], T> parse,
        Func<T, byte[]> format,
        IEqualityComparer<T> comparer,
        int lruCapacity = 256) : ICatalog<T>, IAsyncDisposable where T : notnull
    {
        private const int HeaderSize = sizeof(long);
        private const int SizePrefixSize = sizeof(int);
        private const int BufferSize = 8192;

        private readonly string _filePath = FilePathValidator(filePath, nameof(filePath));
        private readonly Func<byte[], T> _parse = NotNullValidator<Func<byte[], T>>(parse, nameof(parse));
        private readonly Func<T, byte[]> _format = NotNullValidator<Func<T, byte[]>>(format, nameof(format));
        private readonly ClassicLru<T, byte> _lru = new(Environment.ProcessorCount, lruCapacity, comparer ?? EqualityComparer<T>.Default);
        private readonly SemaphoreSlim _lock = new(1, 1);
        private long _headerCount = -1L;
        private long _version = 0L;

        /// <inheritdoc/>
        public IEqualityComparer<T> Comparer => _lru.Comparer;

        /// <inheritdoc/>
        public ValueTask DisposeAsync()
        {
            _lock.Dispose();
            return ValueTask.CompletedTask;
        }

        /// <inheritdoc/>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        public async Task<bool> ContainsAsync(T item, CancellationToken cancellationToken = default)
        {
            // null-элементы не могут содержаться в каталоге.
            if (item is null) return false;

            // Содержится ли в LRU-кэше?
            if (_lru.TryGet(item, out _)) return true;

            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                // Повторная проверка под локом.
                if (_lru.TryGet(item, out _)) return true;

                using var stream = GetFileStream(FileMode.Open, FileAccess.Read, FileShare.Read);
                if (await ContainsFromFileAsync(stream, item, cancellationToken).ConfigureAwait(false))
                {
                    _lru.AddOrUpdate(item, 0);
                    return true;
                }
                return false;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        public async Task<long> CountAsync(CancellationToken cancellationToken = default)
        {
            // Проверяем кэшированное значение.
            var _headerCountCache = Interlocked.Read(ref _headerCount);
            if ( _headerCountCache >= 0) return _headerCountCache;

            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                // Повторная проверка кэшированного значения под локом.
                if (_headerCount >= 0) return _headerCount;

                // Считываем количество элементов из файла.
                using var stream = GetFileStream(FileMode.Open, FileAccess.Read, FileShare.Read);
                _headerCount = await FileCatalog<T>.CountFromFileAsync(stream, cancellationToken).ConfigureAwait(false);
                return _headerCount;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        public async Task<bool> AnyAsync(CancellationToken cancellationToken = default)
            => await CountAsync(cancellationToken).ConfigureAwait(false) > 0;

        /// <inheritdoc/>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
            => EnumerateAsync(cancellationToken).GetAsyncEnumerator(cancellationToken);

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">Если элемент уже есть в каталоге.</exception>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        public async Task AddAsync(T item, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(item);

            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                // Проверяем, есть ли элемент в кэше LRU.
                if (_lru.TryGet(item, out _))
                {
                    _lru.AddOrUpdate(item, 0);
                    throw new InvalidOperationException($"Item already exists in catalog: {item}");
                }

                // Проверяем, есть ли элемент в файле.
                using var stream = GetFileStream(FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
                if (await ContainsFromFileAsync(stream, item, cancellationToken).ConfigureAwait(false))
                {
                    _lru.AddOrUpdate(item, 0);
                    throw new InvalidOperationException($"Item already exists in catalog: {item}");
                }

                // Добавляем элемент в файл.
                await AddToFileAsync(stream, item, cancellationToken).ConfigureAwait(false);
                _lru.AddOrUpdate(item, 0);
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        /// <exception cref="ArgumentNullException">
        /// Возникает когда <paramref name="oldItem"/> или <paramref name="newItem"/> <see langword="null"/>.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Возникает если в репозитории нет элемента с таким идентификатором, либо при попытке установить элемент который вызоват дублирование.
        /// </exception>
        public async Task<bool> TryAddAsync(T item, CancellationToken cancellationToken = default)
        {
            if (item is null) return false;

            try
            {
                await AddAsync(item, cancellationToken).ConfigureAwait(false);
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        /// <inheritdoc/>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        public async Task UpdateAsync(T oldItem, T newItem, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(oldItem);
            ArgumentNullException.ThrowIfNull(newItem);

            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                using var stream = GetFileStream(FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
                if (!await ContainsFromFileAsync(stream, oldItem, cancellationToken).ConfigureAwait(false))
                {
                    throw new InvalidOperationException($"Item not found in catalog: {oldItem}");
                }

                if (Comparer.Equals(oldItem, newItem))
                {
                    // Если старый и новый элементы равны по сравнению, то обновление не требуется.
                    return;
                }

                if (await ContainsFromFileAsync(stream, newItem, cancellationToken).ConfigureAwait(false))
                {
                    throw new InvalidOperationException($"Item already exists in catalog: {newItem}");
                }

                await RemoveFromFileAsync(stream, oldItem, cancellationToken).ConfigureAwait(false);
                await AddToFileAsync(stream, newItem, cancellationToken).ConfigureAwait(false);
                _ = _lru.TryRemove(new KeyValuePair<T, byte>(oldItem, 0));
                _lru.AddOrUpdate(newItem, 0);
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        public async Task<bool> TryUpdateAsync(T oldItem, T newItem, CancellationToken cancellationToken = default)
        {
            if (oldItem is null || newItem is null) return false;

            try
            {
                await UpdateAsync(oldItem, newItem, cancellationToken).ConfigureAwait(false);
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        /// <inheritdoc/>
        /// <exception cref="FileStorageException">Если произошла ошибка при работе с файлом.</exception>
        public async Task<bool> RemoveAsync(T item, CancellationToken cancellationToken = default)
        {
            if (item is null) return false;

            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {

                using var stream = GetFileStream(FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
                if (await RemoveFromFileAsync(stream, item, cancellationToken).ConfigureAwait(false))
                {
                    _ = _lru.TryRemove(new KeyValuePair<T, byte>(item, 0));
                    return true;
                }
                return false;
            }
            finally
            {
                _lock.Release();
            }
        }

        private static string FilePathValidator(string value, string? name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
            if (!System.IO.File.Exists(value))
                throw new FileNotFoundException($"File not found: {value}", value);
            return value;
        }

        private static S NotNullValidator<S>(S value, string? name)
        {
            ArgumentNullException.ThrowIfNull(value, name);
            return value;
        }

        /// <summary>
        /// Открывает поток файла каталога с указанными режимом, правами доступа и параметрами совместного использования.
        /// </summary>
        /// <remarks>
        /// Поток создаётся с поддержкой асинхронных операций.
        /// Ошибки открытия файла преобразуются в <see cref="FileStorageException"/>.
        /// </remarks>
        /// <param name="mode">Режим открытия или создания файла.</param>
        /// <param name="access">Права доступа к файлу.</param>
        /// <param name="share">Параметры совместного доступа к файлу.</param>
        /// <param name="bufferSize">Размер буфера потока в байтах.</param>
        /// <returns>ткрытый поток файла.</returns>
        /// <exception cref="FileStorageException">
        /// Файл или каталог не найден, путь некорректен, доступ запрещён либо произошла ошибка ввода-вывода.
        /// </exception>
        private FileStream GetFileStream(FileMode mode, FileAccess access, FileShare share)
        {
            try
            {
                return new(_filePath, mode, access, share, BufferSize, true);
            }
            catch (Exception fileException)
            when (fileException is FileNotFoundException ||
                  fileException is DirectoryNotFoundException)
            {
                throw new FileStorageException("File not found.", fileException);
            }
            catch (Exception pathException)
            when (pathException is ArgumentException ||
                  pathException is PathTooLongException ||
                  pathException is NotSupportedException)
            {
                throw new FileStorageException("Incorrect file path.", pathException);
            }
            catch (Exception accessException)
            when (accessException is UnauthorizedAccessException ||
                  accessException is System.Security.SecurityException)
            {
                throw new FileStorageException("Access denied.", accessException);
            }
            catch (IOException ioException)
            {
                throw new FileStorageException("I/O error occurred.", ioException);
            }
        }

        /// <summary>
        /// Асинхронно считывает количество элементов непосредственно из заголовка файла каталога.
        /// </summary>
        /// <param name="stream">Поток, представляющий файл каталога.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// Значение количества элементов в файле каталога. Если файл пустой, возвращается <c>0</c>.
        /// </returns>
        /// <remarks>
        /// <para>
        /// Использовать этот метод только после синхронизации с блокировкой, чтобы избежать гонок при чтении количества элементов в файле.
        /// </para>
        /// <para>
        /// Метод считывает первые 8 байт файла и интерпретирует их как знаковое 64-битное целое
        /// в формате big-endian. Отрицательное значение считается признаком поврежденного файла.
        /// </para>
        /// <para>
        /// Заголовок должен содержать не менее <see cref="HeaderSize"/> байт.
        /// </para>
        /// </remarks>
        /// <exception cref="FileStorageException">
        /// Возникает, если файл поврежден, недоступен для чтения или произошла другая I/O-ошибка.
        /// Если считанное значение размера отрицательное, также считается, что файл поврежден.
        /// </exception>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если <paramref name="stream"/> равен <c>null</c>.
        /// </exception>
        private static async Task<long> CountFromFileAsync(Stream stream, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream, nameof(stream));
            var buffer = new byte[HeaderSize];

            if (stream.Length == 0)
            {
                return 0;
            }

            try
            {
                stream.Seek(0, SeekOrigin.Begin);
                await stream.ReadExactlyAsync(buffer, 0, HeaderSize, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception rex)
            {
                throw FileStreamMethodsExceptionsConverter(rex);
            }

            var val = BinaryPrimitives.ReadInt64BigEndian(buffer);
            if (val < 0) // Если значение отрицательное — файл повреждён.
                throw FileDamagedException(new IndexOutOfRangeException("Count should be a non-negative value."));

            return val;
        }

        /// <summary>
        /// Конвертирует 64-битное целое число со знаком в массив из восьми байтов в порядке big-endian.
        /// </summary>
        /// <param name="value">64-битное целое число.</param>
        /// <returns>[ 8 байт: long ]</returns>
        private static byte[] ConvertToBytesArray(long value)
        {
            var buffer = new byte[sizeof(long)];
            BinaryPrimitives.WriteInt64BigEndian(buffer, value);
            return buffer;
        }

        /// <summary>
        /// Ищет элемент в файле каталога.
        /// </summary>
        /// <param name="stream">Поток, представляющий файл каталога.</param>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns><see langword="true"/>, если элемент найден, иначе <see langword="false"/>.</returns>
        /// <exception cref="FileStorageException">
        /// Возникает, если файл поврежден, недоступен для чтения или произошла другая I/O-ошибка.
        /// </exception>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если <paramref name="item"/> или <paramref name="stream"/> равен <see langword="null"/>.
        /// </exception>
        private async Task<bool> ContainsFromFileAsync(Stream stream, T item, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream, nameof(stream));
            ArgumentNullException.ThrowIfNull(item, nameof(item));

            var data = _format(item);

            var size = await FileCatalog<T>.CountFromFileAsync(stream, cancellationToken).ConfigureAwait(false);
            for (long i = 0; i < size; i++)
            {
                var readItemSize = await FileCatalog<T>.ItemSizeFromFileCurrentPositionAsync(stream, cancellationToken).ConfigureAwait(false);
                if (readItemSize != data.Length)
                {
                    // Размеры не совпадают — пропускаем элемент.
                    stream.Seek(readItemSize, SeekOrigin.Current);
                }
                else
                {
                    // Размеры совпадают — читаем элемент и сравниваем.
                    var readItemBytes = await FileCatalog<T>.ItemDataFromFileCurrentPositionAsync(stream, readItemSize, cancellationToken).ConfigureAwait(false);
                    var readItem = _parse(readItemBytes);
                    if (Comparer.Equals(item, readItem))
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Удаляет первый найденный элемент из потока файла.
        /// </summary>
        /// <param name="stream">Поток, представляющий файл каталога.</param>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// <see langword="true"/> если элемент был удален; иначе <see langword="false"/>.
        /// </returns>
        /// <exception cref="FileStorageException">
        /// Возникает, если файл поврежден, недоступен для чтения или произошла другая I/O-ошибка.
        /// </exception>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если <paramref name="item"/> или <paramref name="stream"/> равен <see langword="null"/>.
        /// </exception>
        private async Task<bool> RemoveFromFileAsync(Stream stream, T item, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream, nameof(stream));
            ArgumentNullException.ThrowIfNull(item, nameof(item));

            try
            {
                var data = _format(item);
                var size = await FileCatalog<T>.CountFromFileAsync(stream, cancellationToken).ConfigureAwait(false);

                var offset = 0;
                for (long i = 0; i < size; i++)
                {
                    var readItemSize = await FileCatalog<T>.ItemSizeFromFileCurrentPositionAsync(stream, cancellationToken).ConfigureAwait(false);
                    if (readItemSize != data.Length)
                    {
                        // Размеры не совпадают — пропускаем элемент.
                        stream.Seek(readItemSize, SeekOrigin.Current);
                    }
                    else
                    {
                        // Размеры совпадают — читаем элемент и сравниваем.
                        var readItemBytes = await FileCatalog<T>.ItemDataFromFileCurrentPositionAsync(stream, readItemSize, cancellationToken).ConfigureAwait(false);
                        var readItem = _parse(readItemBytes);
                        if (Comparer.Equals(item, readItem))
                        {
                            offset = readItemSize + SizePrefixSize;
                            break;
                        }
                    }
                }

                // Если элемент не найден, возвращаем false.
                if (offset == 0)
                    return false;

                // Сдвигаем все элементы после удаляемого на размер удаляемого элемента.
                var buffer = new byte[BufferSize];
                if (_headerCount < 0) // Если количество элементов ещё не считано, считываем его.
                {
                    _headerCount = size;
                }
                while (stream.Position < stream.Length)
                {
                    var bytesRead = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), default).ConfigureAwait(false);
                    stream.Seek(-bytesRead - offset, SeekOrigin.Current);
                    await stream.WriteAsync(buffer.AsMemory(0, bytesRead), default).ConfigureAwait(false);
                    stream.Seek(offset, SeekOrigin.Current);
                }
                stream.SetLength(stream.Length - offset); // Уменьшаем длину файла на размер удаляемого элемента.

                // Обновляем количество элементов в заголовке файла.
                stream.Seek(0, SeekOrigin.Begin);
                await stream.WriteAsync(FileCatalog<T>.ConvertToBytesArray(--_headerCount).AsMemory(0, HeaderSize), default).ConfigureAwait(false);
                Interlocked.Increment(ref _version);

                return true;

            }
            catch (Exception ex)
            {
                throw FileStreamMethodsExceptionsConverter(ex);
            }
        }

        /// <summary>
        /// Добавляет элемент в конец файла.
        /// </summary>
        /// <param name="stream">Поток, представляющий файл каталога.</param>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <exception cref="FileStorageException">
        /// Возникает, если файл поврежден, недоступен для чтения или произошла другая I/O-ошибка.
        /// </exception>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если <paramref name="item"/> или <paramref name="stream"/> равен <see langword="null"/>.
        /// </exception>
        private async Task AddToFileAsync(Stream stream, T item, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream, nameof(stream));
            ArgumentNullException.ThrowIfNull(item, nameof(item));

            var data = _format(item);
            var size = FileCatalog<T>.ConvertToBytesArray(data.Length);
            byte[] arr = new byte[size.Length + data.Length];
            Array.Copy(size, 0, arr, 0, size.Length);
            Array.Copy(data, 0, arr, size.Length, data.Length);
            if (_headerCount < 0) // Если количество элементов ещё не считано, считываем его.
            {
                _headerCount = await FileCatalog<T>.CountFromFileAsync(stream, cancellationToken).ConfigureAwait(false);
            }
            try
            {
                stream.Seek(0, SeekOrigin.Begin);
                await stream.WriteAsync(ConvertToBytesArray(++_headerCount).AsMemory(0, HeaderSize), default).ConfigureAwait(false);
                stream.Seek(0, SeekOrigin.End);
                await stream.WriteAsync(arr.AsMemory(0, arr.Length), default).ConfigureAwait(false);
                Interlocked.Increment(ref _version);
            }
            catch (Exception ex)
            {
                throw FileStreamMethodsExceptionsConverter(ex);
            }
        }

        /// <summary>
        /// Считывает размер элемента из файла, находясь на текущей позиции.
        /// </summary>
        /// <remarks>Размер читается как знаковое 32-битное целое число в формате big-endian.</remarks>
        /// <param name="stream">Поток, представляющий файл каталога.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// Значение размера элемента.
        /// </returns>
        /// <exception cref="FileStorageException">
        /// Возникает, если файл поврежден, недоступен для чтения или произошла другая I/O-ошибка.
        /// Если считанное значение размера отрицательное, также считается, что файл поврежден.
        /// </exception>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если <paramref name="stream"/> равен <see langword="null"/>.
        /// </exception>
        private static async Task<int> ItemSizeFromFileCurrentPositionAsync(Stream stream, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream, nameof(stream));
            var readItemSizeBytes = new byte[SizePrefixSize];
            try
            {
                await stream.ReadExactlyAsync(readItemSizeBytes, 0, SizePrefixSize, cancellationToken).ConfigureAwait(false);
            }catch(Exception ex)
            {
                throw FileStreamMethodsExceptionsConverter(ex);
            }
            var val = BinaryPrimitives.ReadInt32BigEndian(readItemSizeBytes);
            if (val < 0) // Если значение отрицательное — файл повреждён.
                throw FileDamagedException(new IndexOutOfRangeException("Size should be a non-negative value."));
            return val;
        }

        /// <summary>
        /// Конвертирует 32-битное целое число со знаком в массив из 4 байт в порядке big-endian.
        /// </summary>
        /// <param name="value">32-битное целое число.</param>
        /// <returns>[ 4 байт: int ]</returns>
        private static byte[] ConvertToBytesArray(int value)
        {
            var buffer = new byte[sizeof(int)];
            BinaryPrimitives.WriteInt32BigEndian(buffer, value);
            return buffer;
        }

        private static async Task<byte[]> ItemDataFromFileCurrentPositionAsync(Stream stream, int size, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream, nameof(stream));
            var data = new byte[size];
            try
            {
                await stream.ReadExactlyAsync(data, 0, size, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw FileStreamMethodsExceptionsConverter(ex);
            }
            return data;
        }

        /// <summary>
        /// Создает исключение, указывающее на поврежденные или некорректные данные файла каталога.
        /// </summary>
        /// <param name="exception">Исключение, которое указывает на повреждение данных каталога.</param>
        /// <returns>
        /// Исключение <see cref="FileStorageException"/> с сообщением "File damaged.",
        /// содержащее указанное исключение в качестве внутреннего исключения.
        /// </returns>
        private static FileStorageException FileDamagedException(Exception? exception)
            => new("File damaged.", exception);

        /// <summary>
        /// Преобразует исключения чтения данных каталога в исключения каталога.
        /// </summary>
        /// <param name="exception">Исключение, возникшее при чтении файла.</param>
        /// <returns>
        /// Исключение <see cref="FileStorageException"/> для поврежденных данных
        /// или ошибок ввода-вывода; для других типов исключений — исходное исключение.
        /// </returns>
        private static Exception FileStreamMethodsExceptionsConverter(Exception exception)
        {
            if (exception is ArgumentOutOfRangeException || exception is EndOfStreamException)
                return FileDamagedException(exception);
            if (exception is IOException)
                return new FileStorageException("I/O error occurred in file.", exception);
            return exception;
        }

        private async IAsyncEnumerable<T> EnumerateAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            long size;
            long versionAtStart;

            using var stream = GetFileStream(FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            // Кратко под _lock: читаем заголовок (count) и текущую версию атомарно.
            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                versionAtStart = Interlocked.Read(ref _version);
                size = await FileCatalog<T>.CountFromFileAsync(stream, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _lock.Release();
            }

            for (long i = 0; i < size; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
                byte[] readItemBytes;
                try
                {
                    if (Interlocked.Read(ref _version) != versionAtStart)
                        throw new FileStorageException($"Catalog '{_filePath}' was modified during enumeration.");

                    var readItemSize = await FileCatalog<T>.ItemSizeFromFileCurrentPositionAsync(stream, cancellationToken).ConfigureAwait(false);
                    readItemBytes = await FileCatalog<T>.ItemDataFromFileCurrentPositionAsync(stream, readItemSize, cancellationToken).ConfigureAwait(false);
                }
                finally
                {
                    _lock.Release();
                }
                var readItem = _parse(readItemBytes);
                yield return readItem;
            }
        }
    }
}
