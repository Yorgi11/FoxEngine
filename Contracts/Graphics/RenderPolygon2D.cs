using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public sealed class RenderPolygon2D
{
    public RenderPolygon2D(IReadOnlyList<Vec2> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        Points = points.ToArray();
    }

    public IReadOnlyList<Vec2> Points { get; }

    public static RenderPolygon2D Square(float sideLength) => new(Polygon2D.SquarePolygon(sideLength));

    public static RenderPolygon2D Rect(Vec2 size) => new(Polygon2D.RectPolygon(size));

    public static RenderPolygon2D Circle(float radius, int resolution = 32) => new(Polygon2D.CirclePolygon(radius, resolution));
}
