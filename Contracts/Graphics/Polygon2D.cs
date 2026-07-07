using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public static class Polygon2D
{
    public static IReadOnlyList<Vec2> SquarePolygon(float sideLength)
    {
        float half = sideLength * 0.5f;
        return
        [
            new Vec2(-half, -half),
            new Vec2(half, -half),
            new Vec2(half, half),
            new Vec2(-half, half)
        ];
    }

    public static IReadOnlyList<Vec2> RectPolygon(Vec2 size)
    {
        float halfX = size.x * 0.5f;
        float halfY = size.y * 0.5f;
        return
        [
            new Vec2(-halfX, -halfY),
            new Vec2(halfX, -halfY),
            new Vec2(halfX, halfY),
            new Vec2(-halfX, halfY)
        ];
    }

    public static Vec2[] CirclePolygon(float radius, int resolution = 32)
    {
        if (resolution < 3)
            resolution = 3;

        Vec2[] points = new Vec2[resolution];
        float angleStep = MathF.Tau / resolution;

        for (int i = 0; i < resolution; i++)
        {
            float angle = i * angleStep;
            points[i] = new Vec2(
                MathF.Cos(angle) * radius,
                MathF.Sin(angle) * radius);
        }

        return points;
    }
}
