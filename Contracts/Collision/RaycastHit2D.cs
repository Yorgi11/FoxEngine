using FoxEngine.Types;

namespace FoxEngine.Contracts.Collision;

public readonly struct RaycastHit2D(Collider2D collider, Vec2 hitPoint, Vec2 normal, float distance)
{
    public readonly bool hit = true;
    public readonly Collider2D? collider = collider;
    public readonly Vec2 hitPoint = hitPoint;
    public readonly Vec2 normal = normal;
    public readonly float distance = distance;
}
