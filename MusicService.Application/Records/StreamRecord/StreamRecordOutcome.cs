namespace MusicService.Application.Records.StreamRecord
{
    /// <summary>
    /// Результат выполнения <see cref="StreamRecordHandler"/>: успех или ошибка.
    /// </summary>
    public sealed class StreamRecordOutcome
    {

        /// <summary>
        /// Успешный результат (не <c>null</c> при <see cref="IsSuccess"/> = <c>true</c>).
        /// </summary>
        public StreamRecordResult? Result { get; }

        /// <summary>
        /// Ошибка (не <c>null</c> при <see cref="IsSuccess"/> = <c>false</c>).
        /// </summary>
        public StreamRecordError? Error { get; }

        /// <summary>
        /// Признак успеха.
        /// </summary>
        public bool IsSuccess => Result is not null;

        /// <summary>
        /// Создаёт успешный результат.
        /// </summary>
        public static StreamRecordOutcome Success(StreamRecordResult result) => new(result, null);

        /// <summary>
        /// Создаёт результат-ошибку.
        /// </summary>
        public static StreamRecordOutcome Failure(StreamRecordError error) => new(null, error);

        private StreamRecordOutcome(StreamRecordResult? result, StreamRecordError? error)
        {
            Result = result;
            Error = error;
        }
    }
}
