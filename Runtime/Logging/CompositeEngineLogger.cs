using FoxEngine.Contracts.Diagnostics;

namespace FoxEngine.Runtime;

public sealed class CompositeEngineLogger(IEnumerable<IEngineLogger> loggers) : IEngineLogger
{
    private readonly IReadOnlyList<IEngineLogger> loggers = [.. loggers.Where(l => l is not null)];

    public void Log(EngineLogLevel level, string message)
    {
        foreach (IEngineLogger logger in loggers)
        {
            try { logger.Log(level, message); }
            catch { }
        }
    }

    public void Log(EngineLogLevel level, string message, Exception exception)
    {
        foreach (IEngineLogger logger in loggers)
        {
            try { logger.Log(level, message, exception); }
            catch { }
        }
    }
}
