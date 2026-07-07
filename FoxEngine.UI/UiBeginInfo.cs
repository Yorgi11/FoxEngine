namespace FoxEngine.UI;

public readonly record struct UiBeginInfo
{
    public required Vec2 ViewSize { get; init; }
    public required float DpiScale { get; init; }
}
