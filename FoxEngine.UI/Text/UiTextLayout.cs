namespace FoxEngine.UI;

public sealed class UiTextLayout
{
    public required IReadOnlyList<UiTextLayoutRun> Runs { get; init; }
    public required Vec2 Size { get; init; }
}

public readonly record struct UiTextLayoutRun
{
    public required string Text { get; init; }
    public required UiTextStyle Style { get; init; }
    public required Vec2 Position { get; init; }
}
