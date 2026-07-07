namespace FoxEngine.Renderer2D;

internal static class PolygonTriangulator
{
    public static bool TryTriangulate(
        IReadOnlyList<Vec2> points,
        List<Vertex2D> vertices,
        List<ushort> indices,
        Color color,
        out string? error)
    {
        error = null;

        if (points.Count < 3)
        {
            error = "Polygon requires at least three points.";
            return false;
        }

        if (points.Count > ushort.MaxValue)
        {
            error = "Polygon has too many points.";
            return false;
        }

        int baseVertex = vertices.Count;
        foreach (Vec2 point in points)
            vertices.Add(new Vertex2D(point, Vec2.Zero, color));

        for (int i = 1; i < points.Count - 1; i++)
        {
            indices.Add((ushort)baseVertex);
            indices.Add((ushort)(baseVertex + i));
            indices.Add((ushort)(baseVertex + i + 1));
        }

        return true;
    }
}
