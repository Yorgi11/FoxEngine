using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public enum PolygonFillMode
{
    Fill,
    Outline,
    FillAndOutline
}

public readonly record struct DrawPolygonOptions
{
    public Color FillColor { get; init; }
    public Color OutlineColor { get; init; }
    public float OutlineThickness { get; init; }
    public PolygonFillMode FillMode { get; init; }
    public int Layer { get; init; }
}
