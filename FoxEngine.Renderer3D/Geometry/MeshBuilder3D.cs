namespace FoxEngine.Renderer3D;

internal static class MeshBuilder3D
{
    public static Bounds3D CalculateBounds(IReadOnlyList<Vertex3D> vertices)
    {
        if (vertices.Count == 0)
            return Bounds3D.Zero;

        Vec3 min = vertices[0].Position;
        Vec3 max = vertices[0].Position;
        for (int i = 1; i < vertices.Count; i++)
        {
            Vec3 p = vertices[i].Position;
            min = new Vec3(MathF.Min(min.x, p.x), MathF.Min(min.y, p.y), MathF.Min(min.z, p.z));
            max = new Vec3(MathF.Max(max.x, p.x), MathF.Max(max.y, p.y), MathF.Max(max.z, p.z));
        }

        return Bounds3D.FromMinMax(min, max);
    }
}
