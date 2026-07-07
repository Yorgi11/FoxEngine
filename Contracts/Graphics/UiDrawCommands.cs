using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public readonly record struct UiTextDrawCommand
{
    public required string Text { get; init; }
    public required UiFontHandle Font { get; init; }
    public required Vec2 Position { get; init; }
    public required float Size { get; init; }
    public required Color Color { get; init; }
    public int Weight { get; init; }
    public bool Italic { get; init; }
    public int Layer { get; init; }
}

public readonly record struct UiRectDrawCommand
{
    public required Rect Rect { get; init; }
    public required Color Color { get; init; }
    public float CornerRadius { get; init; }
    public int Layer { get; init; }
}

public readonly record struct UiCircleDrawCommand
{
    public required Vec2 Center { get; init; }
    public required float Radius { get; init; }
    public required Color Color { get; init; }
    public int Segments { get; init; }
    public int Layer { get; init; }
}

public readonly record struct UiPolygonDrawCommand
{
    public required IReadOnlyList<Vec2> Points { get; init; }
    public required Color Color { get; init; }
    public int Layer { get; init; }
}

public readonly record struct UiTextureDrawCommand
{
    public required ImageHandle Image { get; init; }
    public required Rect Rect { get; init; }
    public required Color Tint { get; init; }
    public int Layer { get; init; }
}
