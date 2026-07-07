namespace FoxEngine.Physics3D;

public sealed class Physics3DEvents
{
    public static Physics3DEvents Empty { get; } = new([], [], [], [], [], []);

    public Physics3DEvents(
        IReadOnlyList<PhysicsBodyMoved3DEvent> bodyMoved,
        IReadOnlyList<PhysicsContactBegin3DEvent> contactBegin,
        IReadOnlyList<PhysicsContactEnd3DEvent> contactEnd,
        IReadOnlyList<PhysicsContactHit3DEvent> contactHit,
        IReadOnlyList<PhysicsSensorBegin3DEvent> sensorBegin,
        IReadOnlyList<PhysicsSensorEnd3DEvent> sensorEnd)
    {
        BodyMoved = bodyMoved;
        ContactBegin = contactBegin;
        ContactEnd = contactEnd;
        ContactHit = contactHit;
        SensorBegin = sensorBegin;
        SensorEnd = sensorEnd;
    }

    public IReadOnlyList<PhysicsBodyMoved3DEvent> BodyMoved { get; }
    public IReadOnlyList<PhysicsContactBegin3DEvent> ContactBegin { get; }
    public IReadOnlyList<PhysicsContactEnd3DEvent> ContactEnd { get; }
    public IReadOnlyList<PhysicsContactHit3DEvent> ContactHit { get; }
    public IReadOnlyList<PhysicsSensorBegin3DEvent> SensorBegin { get; }
    public IReadOnlyList<PhysicsSensorEnd3DEvent> SensorEnd { get; }
}

public readonly struct PhysicsBodyMoved3DEvent
{
    public PhysicsBody3D Body { get; init; }
    public Transform3D Transform { get; init; }
}

public readonly struct PhysicsContactBegin3DEvent
{
    public PhysicsBody3D BodyA { get; init; }
    public PhysicsBody3D BodyB { get; init; }
    public PhysicsShape3D ShapeA { get; init; }
    public PhysicsShape3D ShapeB { get; init; }
}

public readonly struct PhysicsContactEnd3DEvent
{
    public PhysicsBody3D BodyA { get; init; }
    public PhysicsBody3D BodyB { get; init; }
    public PhysicsShape3D ShapeA { get; init; }
    public PhysicsShape3D ShapeB { get; init; }
}

public readonly struct PhysicsContactHit3DEvent
{
    public PhysicsBody3D BodyA { get; init; }
    public PhysicsBody3D BodyB { get; init; }
    public PhysicsShape3D ShapeA { get; init; }
    public PhysicsShape3D ShapeB { get; init; }
    public Vec3 Point { get; init; }
    public Vec3 Normal { get; init; }
    public float ApproachSpeed { get; init; }
}

public readonly struct PhysicsSensorBegin3DEvent
{
    public PhysicsBody3D SensorBody { get; init; }
    public PhysicsBody3D VisitorBody { get; init; }
    public PhysicsShape3D SensorShape { get; init; }
    public PhysicsShape3D VisitorShape { get; init; }
}

public readonly struct PhysicsSensorEnd3DEvent
{
    public PhysicsBody3D SensorBody { get; init; }
    public PhysicsBody3D VisitorBody { get; init; }
    public PhysicsShape3D SensorShape { get; init; }
    public PhysicsShape3D VisitorShape { get; init; }
}
