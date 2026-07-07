using FoxEngine.Contracts.Collision;
using FoxEngine.Types;

namespace FoxEngine.Collision;

public static class Collision2D
{
    private static ICollision2D? current;

    public static IReadOnlyList<Collider2D> Colliders => Required.Colliders;

    internal static void Bind(ICollision2D collision)
    {
        current = collision;
    }

    public static Collider2D AddCollider(Collider2D collider) => Required.AddCollider(collider);

    public static Collider2D AddBox(Vec2 center, Vec2 size, CollisionLayer layer = CollisionLayer.layer1)
        => Required.AddBox(center, size, layer);

    public static Collider2D AddCircle(Vec2 center, float radius, CollisionLayer layer = CollisionLayer.layer1)
        => Required.AddCircle(center, radius, layer);

    public static Collider2D AddPolygon(Vec2 position, IReadOnlyList<Vec2> points, CollisionLayer layer = CollisionLayer.layer1)
        => Required.AddPolygon(position, points, layer);

    public static bool RemoveCollider(Collider2D collider) => Required.RemoveCollider(collider);

    public static void ClearColliders() => Required.ClearColliders();

    public static void SetLayersCollide(CollisionLayer a, CollisionLayer b, bool shouldCollide)
        => Required.SetLayersCollide(a, b, shouldCollide);

    public static bool GetLayersCollide(CollisionLayer a, CollisionLayer b)
        => Required.GetLayersCollide(a, b);

    public static bool Overlaps(Collider2D a, Collider2D b) => Required.Overlaps(a, b);

    public static IReadOnlyList<Collider2D> OverlapCollider(Collider2D collider)
        => Required.OverlapCollider(collider);

    public static RaycastHit2D Raycast(Vec2 start, Vec2 end, params int[] layers)
        => Required.Raycast(start, end, layers);

    public static RaycastHit2D[] RaycastAll(Vec2 start, Vec2 end, params int[] layers)
        => Required.RaycastAll(start, end, layers);

    private static ICollision2D Required => current ?? throw new InvalidOperationException("Collision2D is not bound.");
}
