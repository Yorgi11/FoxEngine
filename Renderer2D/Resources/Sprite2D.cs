using FoxEngine.Contracts.Graphics;

namespace FoxEngine.Renderer2D;

public sealed record Sprite2D
{
    public required ImageHandle Image { get; init; }
    public required Rect SourceRect { get; init; }
    public Vec2 Pivot { get; init; }
    public Color Tint { get; init; } = Color.White;
    public float PixelsPerUnit { get; init; } = 1.0f;
}
