using FoxEngine.Contracts.Collision;
using FoxEngine.Types;

namespace FoxEngine.Collision;

public static class Collision3D
{
    private static ICollision3D? current;

    public static IReadOnlyList<Collider3D> Colliders => Required.Colliders;

    internal static void Bind(ICollision3D collision)
    {
        current = collision;
    }

    public static Collider3D AddCollider(Collider3D collider) => Required.AddCollider(collider);
    public static Collider3D AddBox(Vec3 center, Vec3 size, CollisionLayer layer = CollisionLayer.layer1) => Required.AddBox(center, size, layer);
    public static Collider3D AddSphere(Vec3 center, float radius, CollisionLayer layer = CollisionLayer.layer1) => Required.AddSphere(center, radius, layer);
    public static Collider3D AddCapsule(Vec3 center, float radius, float height, CollisionLayer layer = CollisionLayer.layer1) => Required.AddCapsule(center, radius, height, layer);
    public static Collider3D AddMesh(Vec3 position, IReadOnlyList<Vec3> vertices, IReadOnlyList<int> indices, CollisionLayer layer = CollisionLayer.layer1) => Required.AddMesh(position, vertices, indices, layer);
    public static bool RemoveCollider(Collider3D collider) => Required.RemoveCollider(collider);
    public static void ClearColliders() => Required.ClearColliders();
    public static void SetLayersCollide(CollisionLayer a, CollisionLayer b, bool shouldCollide) => Required.SetLayersCollide(a, b, shouldCollide);
    public static bool GetLayersCollide(CollisionLayer a, CollisionLayer b) => Required.GetLayersCollide(a, b);
    public static bool Overlaps(Collider3D a, Collider3D b) => Required.Overlaps(a, b);
    public static IReadOnlyList<Collider3D> OverlapCollider(Collider3D collider) => Required.OverlapCollider(collider);
    public static RaycastHit3D Raycast(Vec3 start, Vec3 end, params int[] layers) => Required.Raycast(start, end, layers);
    public static RaycastHit3D[] RaycastAll(Vec3 start, Vec3 end, params int[] layers) => Required.RaycastAll(start, end, layers);

    private static ICollision3D Required => current ?? throw new InvalidOperationException("Collision3D is not bound.");
}
