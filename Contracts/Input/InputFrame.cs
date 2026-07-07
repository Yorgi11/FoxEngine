namespace FoxEngine.Contracts.Input;

public readonly record struct InputFrame
{
    public required ulong FrameIndex { get; init; }
    public required double TimestampSeconds { get; init; }
}
