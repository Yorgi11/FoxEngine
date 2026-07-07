using FoxEngine.Types;

namespace FoxEngine.Contracts.Collision;

public sealed class Collider2D
{
    public CollisionLayer layer;
    public bool enabled = true;
    public ColliderShape2D shape = ColliderShape2D.Box;
    public Vec2 position;
    public Vec2 size = Vec2.One;
    public float radius = 0.5f;
    public IReadOnlyList<Vec2> points = Array.Empty<Vec2>();

    public Bounds2D Bounds => shape switch
    {
        ColliderShape2D.Circle => new Bounds2D(position, new Vec2(radius * 2.0f)),
        ColliderShape2D.Polygon => PolygonBounds(position, points),
        _ => new Bounds2D(position, size)
    };

    public static Collider2D Box(Vec2 center, Vec2 size, CollisionLayer layer = CollisionLayer.layer1)
    {
        return new Collider2D
        {
            shape = ColliderShape2D.Box,
            position = center,
            size = size,
            layer = layer
        };
    }

    public static Collider2D Circle(Vec2 center, float radius, CollisionLayer layer = CollisionLayer.layer1)
    {
        return new Collider2D
        {
            shape = ColliderShape2D.Circle,
            position = center,
            radius = MathF.Max(0.0f, radius),
            layer = layer
        };
    }

    public static Collider2D Polygon(Vec2 position, IReadOnlyList<Vec2> points, CollisionLayer layer = CollisionLayer.layer1)
    {
        ArgumentNullException.ThrowIfNull(points);
        return new Collider2D
        {
            shape = ColliderShape2D.Polygon,
            position = position,
            points = points.ToArray(),
            layer = layer
        };
    }

    private static Bounds2D PolygonBounds(Vec2 position, IReadOnlyList<Vec2> points)
    {
        if (points.Count == 0)
            return new Bounds2D(position, Vec2.Zero);

        Vec2 min = position + points[0];
        Vec2 max = min;
        for (int i = 1; i < points.Count; i++)
        {
            Vec2 point = position + points[i];
            min = new Vec2(MathF.Min(min.x, point.x), MathF.Min(min.y, point.y));
            max = new Vec2(MathF.Max(max.x, point.x), MathF.Max(max.y, point.y));
        }

        return Bounds2D.FromMinMax(min, max);
    }
}
