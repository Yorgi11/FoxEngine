using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public readonly record struct DrawSpriteOptions
{
    public Color Tint { get; init; }
    public int Layer { get; init; }
    public bool FlipX { get; init; }
    public bool FlipY { get; init; }
}
