namespace FoxEngine.Contracts;

public readonly record struct EngineResult
{
    public bool Succeeded { get; init; }
    public string? ErrorCode { get; init; }
    public string? Message { get; init; }

    public static EngineResult Success() => new() { Succeeded = true };

    public static EngineResult Failure(string errorCode, string message)
    {
        if (string.IsNullOrWhiteSpace(errorCode))
            throw new ArgumentException("Error code cannot be empty.", nameof(errorCode));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be empty.", nameof(message));

        return new EngineResult
        {
            Succeeded = false,
            ErrorCode = errorCode,
            Message = message
        };
    }
}
