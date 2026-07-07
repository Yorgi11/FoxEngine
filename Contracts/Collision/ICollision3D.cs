using FoxEngine.Contracts.Capabilities;
using FoxEngine.Types;

namespace FoxEngine.Contracts.Collision;

public interface ICollision3D : IEngineCapability
{
    IReadOnlyList<Collider3D> Colliders { get; }

    Collider3D AddCollider(Collider3D collider);

    Collider3D AddBox(Vec3 center, Vec3 size, CollisionLayer layer = CollisionLayer.layer1);

    Collider3D AddSphere(Vec3 center, float radius, CollisionLayer layer = CollisionLayer.layer1);

    Collider3D AddCapsule(Vec3 center, float radius, float height, CollisionLayer layer = CollisionLayer.layer1);

    Collider3D AddMesh(Vec3 position, IReadOnlyList<Vec3> vertices, IReadOnlyList<int> indices, CollisionLayer layer = CollisionLayer.layer1);

    bool RemoveCollider(Collider3D collider);

    void ClearColliders();

    void SetLayersCollide(CollisionLayer a, CollisionLayer b, bool shouldCollide);

    bool GetLayersCollide(CollisionLayer a, CollisionLayer b);

    bool Overlaps(Collider3D a, Collider3D b);

    IReadOnlyList<Collider3D> OverlapCollider(Collider3D collider);

    RaycastHit3D Raycast(Vec3 start, Vec3 end, params int[] layers);

    RaycastHit3D[] RaycastAll(Vec3 start, Vec3 end, params int[] layers);
}
