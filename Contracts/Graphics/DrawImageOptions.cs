using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public readonly record struct DrawImageOptions
{
    public Color Tint { get; init; }
    public int Layer { get; init; }
}
