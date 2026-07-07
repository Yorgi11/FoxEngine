namespace FoxEngine.Contracts.Windowing;

public readonly record struct WindowDescriptor
{
    public required string Title { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public WindowMode Mode { get; init; }
    public bool Resizable { get; init; }
    public bool Visible { get; init; }
}
