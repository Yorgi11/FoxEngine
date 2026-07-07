using FoxEngine.Contracts.Diagnostics;

namespace FoxEngine.Runtime;

public sealed class ConsoleEngineLogger : IEngineLogger
{
    public void Log(EngineLogLevel level, string message)
    {
        Write(level, message, null);
    }

    public void Log(EngineLogLevel level, string message, Exception exception)
    {
        Write(level, message, exception);
    }

    private static void Write(EngineLogLevel level, string message, Exception? exception)
    {
        string line = $"[{DateTimeOffset.Now:O}] [{level}] {message}";
        TextWriter writer = level >= EngineLogLevel.Warning ? Console.Error : Console.Out;
        writer.WriteLine(line);

        if (exception is not null)
            writer.WriteLine(exception);
    }
}
