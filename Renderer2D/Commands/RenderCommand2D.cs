using FoxEngine.Contracts.Graphics;

namespace FoxEngine.Renderer2D;

internal enum RenderCommandKind2D
{
    Image,
    Sprite,
    PolygonFill,
    PolygonOutline,
    Line,
    Text
}

internal sealed record RenderCommand2D
{
    public required RenderCommandKind2D Kind { get; init; }
    public ImageHandle Image { get; init; }
    public SpriteHandle Sprite { get; init; }
    public PolygonHandle Polygon { get; init; }
    public IReadOnlyList<Vec2>? Points { get; init; }
    public required Transform2D Transform { get; init; }
    public Vec2 LineStart { get; init; }
    public Vec2 LineEnd { get; init; }
    public string? Text { get; init; }
    public float TextSize { get; init; }
    public string? FontFamily { get; init; }
    public int FontWeight { get; init; }
    public bool FontItalic { get; init; }
    public required Color Color { get; init; }
    public Rect? SourceRect { get; init; }
    public Rect? Clip { get; init; }
    public required int Layer { get; init; }
    public ulong SubmissionIndex { get; init; }
    public float OutlineThickness { get; init; }
}
