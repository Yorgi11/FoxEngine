namespace FoxEngine.Contracts.Windowing;

public readonly record struct WindowResizeEvent
{
    public required WindowHandle Window { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
}

public readonly record struct WindowCloseEvent
{
    public required WindowHandle Window { get; init; }
}
