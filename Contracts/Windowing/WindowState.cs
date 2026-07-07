namespace FoxEngine.Contracts.Windowing;

public readonly record struct WindowState
{
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required WindowMode Mode { get; init; }
    public required bool IsFocused { get; init; }
    public required bool IsMinimized { get; init; }
}
