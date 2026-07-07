using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public readonly record struct DrawLineOptions
{
    public Color Color { get; init; }
    public float Thickness { get; init; }
    public int Layer { get; init; }
}
