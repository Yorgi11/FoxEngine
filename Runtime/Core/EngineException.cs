namespace FoxEngine.Runtime;

public sealed class EngineException : Exception
{
    public EngineException(string message)
        : base(message)
    { }

    public EngineException(string message, Exception innerException)
        : base(message, innerException)
    { }
}
