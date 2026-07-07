namespace FoxEngine.Renderer3D;

internal readonly record struct Frustum
{
    public bool Intersects(Bounds3D bounds) => true;
}
