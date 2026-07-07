namespace FoxEngine.Runtime;

public sealed record EngineRunOptions
{
    public bool RunUntilStopRequested { get; init; } = true;
    public int? MaxFrames { get; init; }
    public double? MaxRunSeconds { get; init; }
    public int TargetFramesPerSecond { get; init; } = 60;
    public CancellationToken CancellationToken { get; init; } = default;
}
