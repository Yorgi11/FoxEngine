using FoxEngine.Types;

namespace FoxEngine.Contracts.Collision;

public readonly struct RaycastHit3D(Collider3D collider, Vec3 hitPoint, Vec3 normal, float distance)
{
    public readonly bool hit = true;
    public readonly Collider3D? collider = collider;
    public readonly Vec3 hitPoint = hitPoint;
    public readonly Vec3 normal = normal;
    public readonly float distance = distance;
}
