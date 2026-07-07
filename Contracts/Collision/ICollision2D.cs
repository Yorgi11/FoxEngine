using FoxEngine.Contracts.Capabilities;
using FoxEngine.Types;

namespace FoxEngine.Contracts.Collision;

public interface ICollision2D : IEngineCapability
{
    IReadOnlyList<Collider2D> Colliders { get; }

    Collider2D AddCollider(Collider2D collider);

    Collider2D AddBox(Vec2 center, Vec2 size, CollisionLayer layer = CollisionLayer.layer1);

    Collider2D AddCircle(Vec2 center, float radius, CollisionLayer layer = CollisionLayer.layer1);

    Collider2D AddPolygon(Vec2 position, IReadOnlyList<Vec2> points, CollisionLayer layer = CollisionLayer.layer1);

    bool RemoveCollider(Collider2D collider);

    void ClearColliders();

    void SetLayersCollide(CollisionLayer a, CollisionLayer b, bool shouldCollide);

    bool GetLayersCollide(CollisionLayer a, CollisionLayer b);

    bool Overlaps(Collider2D a, Collider2D b);

    IReadOnlyList<Collider2D> OverlapCollider(Collider2D collider);

    RaycastHit2D Raycast(Vec2 start, Vec2 end, params int[] layers);

    RaycastHit2D[] RaycastAll(Vec2 start, Vec2 end, params int[] layers);
}
