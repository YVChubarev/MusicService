# MusicService.Api

REST API для управления музыкальной библиотекой: артисты, песни и записи (аудиоверсии песен) с загрузкой исходников, хранением нескольких качеств аудио и обложек.

## Возможности

- CRUD для **артистов** и **песен**.
- **Записи** — аудиоверсии песен с обложками и несколькими качествами (`low` / `medium` / `high` / `lossless`).
- **Стриминг аудио** с поддержкой `Range`-запросов (перемотка в плеере).
- **Случайная запись** — удобно для «shuffle»-сценариев.
- **Загрузка файлов** до 2 ГБ через `multipart/form-data`.
- Единый формат ошибок — **RFC 7807 Problem Details**.
- **OpenAPI 3 + Swagger UI** с русскоязычной документацией из XML-комментариев.

## Архитектура

Проект разделён на слои (Clean-ish Architecture):

```
MusicService.Api            — контроллеры, DI-регистрация, Swagger, обработка исключений
MusicService.Application    — сервисы (ArtistService, SongService, RecordService), DTO
MusicService.Domain         — сущности (Artist, Song, Record) и доменные правила
MusicService.SharedKernel   — общие абстракции (IRepository<T>, IUploadStorage)
```

- **Хранилище файловое** (`*.json` для метаданных + бинарные файлы для медиа).
- Регистрация сервисов — через `ServiceCollectionExtensions`.
- Доменные исключения транслируются в HTTP-ответы через `DomainExceptionHandler`.

## Требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Никаких внешних БД/брокеров не требуется — всё хранится в файлах.

## Конфигурация

Все пути задаются в `appsettings.json` (или `appsettings.Development.json`, переменных окружения и т.д.) в секции `Storage`:

```json
{
  "Storage": {
    "ArtistsFilePath": "data/artists.json",
    "SongsFilePath": "data/songs.json",
    "RecordsFilePath": "data/records.json",
    "UploadsPath": "data/uploads",
    "MediaPath": "data/media"
  }
}
```

| Ключ | Назначение |
|------|-----------|
| `Storage:ArtistsFilePath` | JSON-файл со списком артистов |
| `Storage:SongsFilePath` | JSON-файл со списком песен |
| `Storage:RecordsFilePath` | JSON-файл со списком записей |
| `Storage:UploadsPath` | Каталог для загруженных исходников |
| `Storage:MediaPath` | Каталог для обработанных аудио и обложек |

> ⚠️ Если какой-то из ключей не задан, приложение упадёт при старте с `InvalidOperationException` — конфигурация должна быть полной.

## Инициализация хранилища

При старте приложение **само создаёт** недостающие каталоги и JSON-файлы метаданных. Это происходит в `StorageInitializer.EnsureStorageInitialized`, который вызывается из `Program.cs` до запуска сервера.

Поведение:

| Что отсутствует | Что происходит |
|-----------------|----------------|
| Каталог (`data/`, `data/uploads/`, `data/media/`) | Создаётся, в лог пишется `Warning` |
| JSON-файл (`artists.json`, `songs.json`, `records.json`) | Создаётся с содержимым `[]`, в лог пишется `Warning` |
| Ключ `Storage:*` в конфигурации | `InvalidOperationException` на старте (fail fast) |

Пример лога при первом запуске на чистой машине:

```
warn: MusicService.Storage[0]
      Storage directory /app/data did not exist. Created empty.
warn: MusicService.Storage[0]
      Storage file /app/data/artists.json did not exist. Created empty.
warn: MusicService.Storage[0]
      Storage file /app/data/songs.json did not exist. Created empty.
warn: MusicService.Storage[0]
      Storage file /app/data/records.json did not exist. Created empty.
```

> ⚠️ Если вы **не хотите**, чтобы файлы создавались автоматически (например, в продакшене с предварительно подготовленным хранилищем) — отключите вызов `EnsureStorageInitialized` или запускайте с уже существующими файлами. Warning'ов в этом случае не будет, потому что создавать нечего.

Файлы должны содержать валидный JSON-массив (`[]` для пустого хранилища). Если вы создаёте их вручную — не оставляйте пустыми.

## Как запустить

1. Установите .NET 10 SDK.
2. Клонируйте репозиторий.
3. В корневой папке выполните:
   ```bash
   dotnet run
   ```

   ## Swagger / OpenAPI

В **Development**-окружении доступны:

| Ресурс | URL |
|--------|-----|
| Swagger UI | `/swagger` |
| OpenAPI JSON | `/openapi/v1.json` |

Описания эндпоинтов берутся из `/// <summary>`, `/// <remarks>`, `/// <param>`, `/// <response>` в контроллерах и из `/// <summary>` у свойств DTO. Чтобы они попадали в JSON, в проекте настроены кастомные трансформеры (`IOpenApiOperationTransformer`, `IOpenApiSchemaTransformer`).
   
## Эндпоинты

Базовый путь — корень приложения. Все запросы и ответы — `application/json`, кроме отдачи медиа.

### Артисты

| Метод | Путь | Описание | Коды |
|-------|------|----------|------|
| `POST` | `/artists` | Создать артиста | `201`, `400` |
| `GET` | `/artists/{id}` | Получить артиста | `200`, `404` |
| `PUT` | `/artists/{id}` | Обновить артиста | `200`, `400`, `404` |
| `DELETE` | `/artists/{id}` | Удалить артиста | `204`, `404` |

**Пример создания:**

```http
POST /artists
Content-Type: application/json

{
  "name": "The Beatles",
  "beginDate": "1960-01-01",
  "endDate": "1970-04-10",
  "description": "Британская рок-группа"
}
```

Ответ `201 Created`:

```json
{
  "id": "3f2504e0-4f89-11d3-9a0c-0305e82c3301",
  "name": "The Beatles",
  "beginDate": "1960-01-01T00:00:00",
  "endDate": "1970-04-10T00:00:00",
  "description": "Британская рок-группа"
}
```

Заголовок `Location` указывает на `GET /artists/{id}`.

### Песни

| Метод | Путь | Описание | Коды |
|-------|------|----------|------|
| `POST` | `/songs` | Создать песню | `201`, `400` |
| `GET` | `/songs/{id}` | Получить песню | `200`, `404` |
| `PUT` | `/songs/{id}` | Обновить песню | `200`, `400`, `404` |
| `DELETE` | `/songs/{id}` | Удалить песню | `204`, `404` |

**Пример создания:**

```http
POST /songs
Content-Type: application/json

{
  "title": "Yesterday",
  "artistId": "3f2504e0-4f89-11d3-9a0c-0305e82c3301",
  "duration": "00:02:05",
  "genre": "Rock"
}
```

### Записи

| Метод | Путь | Описание | Коды |
|-------|------|----------|------|
| `POST` | `/songs/{songId}/records` | Создать запись для песни | `201`, `400`, `404` |
| `GET` | `/records/{id}` | Получить запись | `200`, `404` |
| `DELETE` | `/records/{id}` | Удалить запись | `204`, `404` |
| `GET` | `/records/random` | Случайная запись | `200`, `404` |
| `GET` | `/records/{id}/cover` | Обложка | `200`, `404` |
| `GET` | `/records/{id}/audio/{quality?}` | Аудио указанного качества | `200`, `400`, `404` |

**Пример создания записи:**

```http
POST /songs/3f2504e0-4f89-11d3-9a0c-0305e82c3301/records
Content-Type: application/json

{
  "title": "Yesterday (Remastered)",
  "sourceAudioUploadId": "8c8e4c1a-7b2f-4d5e-9f11-2a3b4c5d6e7f"
}
```

- `sourceAudioUploadId` — идентификатор, полученный из `POST /uploads`.
- В ответе `Location` указывает на `GET /records/{id}`.

**Стриминг аудио:**

```http
GET /records/{id}/audio/lossless
```

Поддерживает `Range`-запросы. Если `quality` не указан — отдаётся максимальное доступное качество. Если запрошенное качество не найдено — `404`.

**Случайная запись:**

```http
GET /records/random
```

Возвращает `RecordDto` или `404`, если в хранилище нет ни одной записи.

### Загрузка файлов

| Метод | Путь | Описание | Коды |
|-------|------|----------|------|
| `POST` | `/uploads` | Загрузить исходник | `201`, `400` |

```http
POST /uploads
Content-Type: multipart/form-data; boundary=----abc

------abc
Content-Disposition: form-data; name="file"; filename="yesterday.flac"
Content-Type: audio/flac

<binary>
------abc--
```

Ограничения:
- размер — не более **2 ГБ** (`RequestSizeLimit`);
- пустой файл → `400`.

Ответ `201 Created`:

```json
{
  "id": "8c8e4c1a-7b2f-4d5e-9f11-2a3b4c5d6e7f",
  "fileName": "yesterday.flac",
  "size": 31457280
}
```

---

## Сценарий: как создать запись

1. **Создать артиста:** `POST /artists` → `artistId`.
2. **Создать песню:** `POST /songs` с `artistId` → `songId`.
3. **Загрузить исходник:** `POST /uploads` (multipart) → `uploadId`.
4. **Создать запись:** `POST /songs/{songId}/records` с `sourceAudioUploadId = uploadId` → `recordId`.
5. **Слушать:** `GET /records/{recordId}/audio/{quality}`.

---

## Качества аудио

Допустимые значения параметра `quality` (регистр не важен):

| Значение | Описание |
|----------|----------|
| `low` | Низкое качество (низкий битрейт) |
| `medium` | Среднее качество |
| `high` | Высокое качество |
| `lossless` | Без потерь (FLAC/WAV) |

Если параметр не передан — отдаётся **максимальное доступное** качество из `AvailableQualities`.

Неизвестное значение → `400 Bad Request` с `ProblemDetails`.

---

## Формат ошибок

Все ошибки возвращаются в формате **RFC 7807 Problem Details** (`application/problem+json`):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Unknown audio quality 'super'.",
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01"
}
```

Доменные исключения транслируются в HTTP-ответы глобальным `DomainExceptionHandler`. Валидация моделей ASP.NET Core также сериализуется в `ProblemDetails` (подключён `AddProblemDetails()`).

---

## Хранилище

- **Метаданные** — JSON-файлы (`data/artists.json`, `data/songs.json`, `data/records.json`).
- **Загруженные исходники** — `data/uploads/<id>.<ext>`.
- **Обработанные медиа и обложки** — `data/media/…`.

Хранилище файловое, потокобезопасность обеспечивается репозиториями. Для продакшена рекомендуется заменить реализацию `IRepository<T>` и `IUploadStorage` на БД/объектное хранилище.

### Особенности валидации (POST /songs)

Поле title обязательно для заполнения. Если оно пустое или состоит из пробелов, вернется 400 Bad Request.

Пример тела запроса:
```http
POST http://localhost:5095/songs
Content-Type: application/json

{
  "title": "Bohemian Rhapsody",
  "album": "My Album",
  "mainArtists": ["Queen"],
  "featuringArtists": [],
  "genres": ["Rock"],
  "releaseDate": "1988-02-12",
  "trackNumber": 1,
  "audioStreamUrl": "https://example.com/audio.mp3",
  "coverUrl": "https://example.com/logo.jpg",
  "videoUrl": "https://example.com/vidro.mp4",
  "lyrics": "Song text"
}
```

## Лицензия

Проект распространяется под **PolyForm Noncommercial License 1.0.0**.

Кратко:
- ✅ **Можно:** использовать, изменять и распространять код в любых
  некоммерческих целях — личные проекты, учёба, хобби, исследования,
  а также использование в некоммерческих организациях (образование,
  благотворительность, госучреждения, здравоохранение).
- ❌ **Нельзя:** использовать в коммерческих целях — продавать, включать
  в платные продукты и сервисы, предоставлять платный доступ.
- ⚠️ **Без гарантий:** программа предоставляется «как есть» (as is),
  автор не несёт ответственности за возможный ущерб.

  Полный текст: [LICENSE](./LICENSE) или
https://polyformproject.org/licenses/noncommercial/1.0.0
