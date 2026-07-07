namespace FoxEngine.Contracts.Diagnostics;

public interface IEngineLogger
{
    void Log(EngineLogLevel level, string message);

    void Log(EngineLogLevel level, string message, Exception exception);
}
