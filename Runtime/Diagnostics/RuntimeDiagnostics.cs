using FoxEngine.Contracts.Diagnostics;

namespace FoxEngine.Runtime;

public sealed record RuntimeDiagnostics
{
    public required EngineState State { get; init; }
    public required ValidationResult ValidationResult { get; init; }
}
