namespace FoxEngine.Physics3D;

public readonly struct PhysicsBody3DDesc
{
    public PhysicsBodyType3D Type { get; init; }
    public Transform3D Transform { get; init; }
    public bool EnableContactEvents { get; init; }
    public bool EnableSensorEvents { get; init; }
    public bool EnableHitEvents { get; init; }
    public bool IsSensor { get; init; }
}
