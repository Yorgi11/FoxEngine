using FoxEngine.Contracts.Collision;

namespace FoxEngine.Physics3D;

public readonly struct PhysicsCollisionFilter3D
{
    public CollisionLayer Layer { get; init; }
    public int CollidesWith { get; init; }

    public static PhysicsCollisionFilter3D Default => new()
    {
        Layer = CollisionLayer.layer1,
        CollidesWith = AllLayers
    };

    public const int AllLayers =
        (1 << (int)CollisionLayer.layer1) |
        (1 << (int)CollisionLayer.layer2) |
        (1 << (int)CollisionLayer.layer3);

    internal PhysicsCollisionFilter3D Normalize()
    {
        return new PhysicsCollisionFilter3D
        {
            Layer = Layer,
            CollidesWith = CollidesWith != 0 ? CollidesWith : AllLayers
        };
    }
}

public readonly struct BoxShape3DDesc
{
    public Vec3 HalfExtents { get; init; }
    public PhysicsMaterial3D Material { get; init; }
    public float Density { get; init; }
    public PhysicsCollisionFilter3D Filter { get; init; }
}

public readonly struct SphereShape3DDesc
{
    public float Radius { get; init; }
    public Vec3 LocalCenter { get; init; }
    public PhysicsMaterial3D Material { get; init; }
    public float Density { get; init; }
    public PhysicsCollisionFilter3D Filter { get; init; }
}

public readonly struct CapsuleShape3DDesc
{
    public Vec3 LocalPointA { get; init; }
    public Vec3 LocalPointB { get; init; }
    public float Radius { get; init; }
    public PhysicsMaterial3D Material { get; init; }
    public float Density { get; init; }
    public PhysicsCollisionFilter3D Filter { get; init; }
}

public readonly struct MeshShape3DDesc
{
    public PhysicsMesh3D Mesh { get; init; }
    public Vec3 Scale { get; init; }
    public PhysicsMaterial3D Material { get; init; }
    public float Density { get; init; }
    public PhysicsCollisionFilter3D Filter { get; init; }
}

public readonly struct HeightFieldShape3DDesc
{
    public PhysicsHeightField3D HeightField { get; init; }
    public PhysicsMaterial3D Material { get; init; }
    public float Density { get; init; }
    public PhysicsCollisionFilter3D Filter { get; init; }
}
