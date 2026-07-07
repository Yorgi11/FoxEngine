namespace FoxEngine.Runtime;

public enum EngineExitCode
{
    Success = 0,
    ValidationFailed = 1,
    StartupFailed = 2,
    RuntimeError = 3,
    ShutdownError = 4,
    UnknownError = 99
}
