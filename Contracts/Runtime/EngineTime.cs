namespace FoxEngine.Contracts.Runtime;

public readonly record struct EngineTime
{
    public required double TotalSeconds { get; init; }
    public required float DeltaSeconds { get; init; }
    public required float FixedDeltaSeconds { get; init; }
    public required ulong FrameIndex { get; init; }
    public required ulong FixedFrameIndex { get; init; }
}
