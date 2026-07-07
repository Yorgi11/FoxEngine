using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public readonly record struct DrawTextOptions
{
    public Color Color { get; init; }
    public float Size { get; init; }
    public string? FontFamily { get; init; }
    public int Weight { get; init; }
    public bool Italic { get; init; }
    public int Layer { get; init; }
}
