using FoxEngine.Contracts.Diagnostics;

namespace FoxEngine.Runtime;

public sealed class NullEngineLogger : IEngineLogger
{
    public static NullEngineLogger Instance { get; } = new();

    private NullEngineLogger() { }

    public void Log(EngineLogLevel level, string message) { }

    public void Log(EngineLogLevel level, string message, Exception exception) { }
}
