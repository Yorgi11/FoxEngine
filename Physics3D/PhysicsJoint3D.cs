namespace FoxEngine.Physics3D;

public enum PhysicsJoint3DType
{
    Parallel,
    Distance,
    Filter,
    Motor,
    Prismatic,
    Revolute,
    Spherical,
    Weld,
    Wheel
}

public sealed class PhysicsJoint3D : IDisposable
{
    private readonly IPhysicsJoint3DBackend backend;
    private bool disposed;

    internal PhysicsJoint3D(PhysicsJoint3DType type, PhysicsBody3D bodyA, PhysicsBody3D bodyB, IPhysicsJoint3DBackend backend)
    {
        Type = type;
        BodyA = bodyA ?? throw new ArgumentNullException(nameof(bodyA));
        BodyB = bodyB ?? throw new ArgumentNullException(nameof(bodyB));
        this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
    }

    internal IPhysicsJoint3DBackend Backend => backend;

    public PhysicsJoint3DType Type { get; }
    public PhysicsBody3D BodyA { get; }
    public PhysicsBody3D BodyB { get; }

    public Vec3 ConstraintForce
    {
        get
        {
            ThrowIfDisposed();
            return backend.ConstraintForce;
        }
    }

    public Vec3 ConstraintTorque
    {
        get
        {
            ThrowIfDisposed();
            return backend.ConstraintTorque;
        }
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        backend.Dispose();
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
    }
}

public readonly struct PhysicsJoint3DBaseDesc
{
    public PhysicsBody3D BodyA { get; init; }
    public PhysicsBody3D BodyB { get; init; }
    public Transform3D LocalFrameA { get; init; }
    public Transform3D LocalFrameB { get; init; }
    public bool CollideConnected { get; init; }
    public float ForceThreshold { get; init; }
    public float TorqueThreshold { get; init; }
    public float ConstraintHertz { get; init; }
    public float ConstraintDampingRatio { get; init; }
    public float DrawScale { get; init; }
}

public readonly struct DistanceJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
    public float Length { get; init; }
    public bool EnableSpring { get; init; }
    public float LowerSpringForce { get; init; }
    public float UpperSpringForce { get; init; }
    public float Hertz { get; init; }
    public float DampingRatio { get; init; }
    public bool EnableLimit { get; init; }
    public float MinLength { get; init; }
    public float MaxLength { get; init; }
    public bool EnableMotor { get; init; }
    public float MaxMotorForce { get; init; }
    public float MotorSpeed { get; init; }
}

public readonly struct WeldJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
    public float LinearHertz { get; init; }
    public float AngularHertz { get; init; }
    public float LinearDampingRatio { get; init; }
    public float AngularDampingRatio { get; init; }
}

public readonly struct ParallelJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
    public float Hertz { get; init; }
    public float DampingRatio { get; init; }
    public float MaxTorque { get; init; }
}

public readonly struct FilterJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
}

public readonly struct MotorJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
    public Vec3 LinearVelocity { get; init; }
    public float MaxVelocityForce { get; init; }
    public Vec3 AngularVelocity { get; init; }
    public float MaxVelocityTorque { get; init; }
    public float LinearHertz { get; init; }
    public float LinearDampingRatio { get; init; }
    public float MaxSpringForce { get; init; }
    public float AngularHertz { get; init; }
    public float AngularDampingRatio { get; init; }
    public float MaxSpringTorque { get; init; }
}

public readonly struct PrismaticJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
    public bool EnableSpring { get; init; }
    public float Hertz { get; init; }
    public float DampingRatio { get; init; }
    public float TargetTranslation { get; init; }
    public bool EnableLimit { get; init; }
    public float LowerTranslation { get; init; }
    public float UpperTranslation { get; init; }
    public bool EnableMotor { get; init; }
    public float MaxMotorForce { get; init; }
    public float MotorSpeed { get; init; }
}

public readonly struct RevoluteJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
    public float TargetAngle { get; init; }
    public bool EnableSpring { get; init; }
    public float Hertz { get; init; }
    public float DampingRatio { get; init; }
    public bool EnableLimit { get; init; }
    public float LowerAngle { get; init; }
    public float UpperAngle { get; init; }
    public bool EnableMotor { get; init; }
    public float MaxMotorTorque { get; init; }
    public float MotorSpeed { get; init; }
}

public readonly struct SphericalJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
    public bool EnableSpring { get; init; }
    public float Hertz { get; init; }
    public float DampingRatio { get; init; }
    public Quat TargetRotation { get; init; }
    public bool EnableConeLimit { get; init; }
    public float ConeAngle { get; init; }
    public bool EnableTwistLimit { get; init; }
    public float LowerTwistAngle { get; init; }
    public float UpperTwistAngle { get; init; }
    public bool EnableMotor { get; init; }
    public float MaxMotorTorque { get; init; }
    public Vec3 MotorVelocity { get; init; }
}

public readonly struct WheelJoint3DDesc
{
    public PhysicsJoint3DBaseDesc Base { get; init; }
    public bool EnableSuspensionSpring { get; init; }
    public float SuspensionHertz { get; init; }
    public float SuspensionDampingRatio { get; init; }
    public bool EnableSuspensionLimit { get; init; }
    public float LowerSuspensionLimit { get; init; }
    public float UpperSuspensionLimit { get; init; }
    public bool EnableSpinMotor { get; init; }
    public float MaxSpinTorque { get; init; }
    public float SpinSpeed { get; init; }
    public bool EnableSteering { get; init; }
    public float SteeringHertz { get; init; }
    public float SteeringDampingRatio { get; init; }
    public float TargetSteeringAngle { get; init; }
    public float MaxSteeringTorque { get; init; }
    public bool EnableSteeringLimit { get; init; }
    public float LowerSteeringLimit { get; init; }
    public float UpperSteeringLimit { get; init; }
}
