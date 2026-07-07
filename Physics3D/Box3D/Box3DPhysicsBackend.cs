using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Collision;
using FoxEngine.Contracts.Physics3D;
using FoxEngine.Contracts.Runtime;
using FoxEngine.Physics3D.Box3D.Native;
using System.Runtime.InteropServices;

namespace FoxEngine.Physics3D.Box3D;

internal sealed class Box3DPhysicsBackend : IPhysics3D, IPhysics3DUpdateDriver, IDisposable
{
    private readonly List<Physics3DTransformBinding> transformBindings = [];
    private readonly List<PhysicsBodyMoved3DEvent> bodyMovedEvents = [];
    private readonly List<PhysicsContactBegin3DEvent> contactBeginEvents = [];
    private readonly List<PhysicsContactEnd3DEvent> contactEndEvents = [];
    private readonly List<PhysicsContactHit3DEvent> contactHitEvents = [];
    private readonly List<PhysicsSensorBegin3DEvent> sensorBeginEvents = [];
    private readonly List<PhysicsSensorEnd3DEvent> sensorEndEvents = [];
    private PhysicsWorld3D? defaultWorld;
    private float accumulatedSeconds;
    private bool disposed;

    public CapabilityId CapabilityId => Capabilities.Physics3D;

    public bool IsDoublePrecision
    {
        get
        {
            ThrowIfDisposed();
            Box3DNativeLibrary.EnsureLoaded();
            return Box3DNative.b3IsDoublePrecision();
        }
    }

    public PhysicsWorld3D DefaultWorld
    {
        get
        {
            ThrowIfDisposed();
            return defaultWorld ??= CreateWorld(PhysicsWorld3DConfig.Default);
        }
    }

    public PhysicsWorld3D CreateWorld(PhysicsWorld3DConfig config)
    {
        ThrowIfDisposed();
        Box3DNativeLibrary.EnsureLoaded();

        PhysicsWorld3DConfig normalized = config.Normalize();
        B3WorldDef worldDef = Box3DNative.b3DefaultWorldDef();
        worldDef.Gravity = B3Vec3.From(normalized.Gravity);
        worldDef.EnableSleep = normalized.EnableSleep;
        worldDef.WorkerCount = (uint)normalized.WorkerCount;

        B3WorldId worldId = Box3DNative.b3CreateWorld(in worldDef);
        if (worldId.IsNull || !Box3DNative.b3World_IsValid(worldId))
            throw new InvalidOperationException("Box3D failed to create a valid physics world.");

        return new PhysicsWorld3D(normalized, new Box3DPhysicsWorld(worldId, normalized));
    }

    public PhysicsRecording3D CreateRecording(int byteCapacity)
    {
        ThrowIfDisposed();
        Box3DNativeLibrary.EnsureLoaded();
        if (byteCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(byteCapacity), "Physics recording capacity must be greater than zero.");

        IntPtr recording = Box3DNative.b3CreateRecording(byteCapacity);
        if (recording == IntPtr.Zero)
            throw new InvalidOperationException("Box3D failed to create a recording.");

        return new PhysicsRecording3D(new Box3DPhysicsRecording(recording));
    }

    public PhysicsRecording3D LoadRecording(string path)
    {
        ThrowIfDisposed();
        Box3DNativeLibrary.EnsureLoaded();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        IntPtr recording = Box3DNative.b3LoadRecordingFromFile(path);
        if (recording == IntPtr.Zero)
            throw new InvalidOperationException($"Box3D failed to load recording '{path}'.");

        return new PhysicsRecording3D(new Box3DPhysicsRecording(recording));
    }

    public PhysicsMesh3D CreateMesh(PhysicsMesh3DDesc desc)
    {
        ThrowIfDisposed();
        Box3DNativeLibrary.EnsureLoaded();

        Vec3[] vertices = desc.Vertices?.ToArray() ?? throw new ArgumentNullException(nameof(desc), "Mesh vertices cannot be null.");
        int[] indices = desc.Indices?.ToArray() ?? throw new ArgumentNullException(nameof(desc), "Mesh indices cannot be null.");
        if (vertices.Length < 3)
            throw new ArgumentOutOfRangeException(nameof(desc), "A Physics3D mesh needs at least three vertices.");

        if (indices.Length < 3 || indices.Length % 3 != 0)
            throw new ArgumentOutOfRangeException(nameof(desc), "A Physics3D mesh index buffer must contain one or more triangles.");

        for (int i = 0; i < indices.Length; i++)
        {
            if (indices[i] < 0 || indices[i] >= vertices.Length)
                throw new ArgumentOutOfRangeException(nameof(desc), $"Mesh index {indices[i]} at position {i} is outside the vertex buffer.");
        }

        B3Vec3[] nativeVertices = new B3Vec3[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
            nativeVertices[i] = B3Vec3.From(vertices[i]);

        unsafe
        {
            fixed (B3Vec3* vertexPtr = nativeVertices)
            fixed (int* indexPtr = indices)
            {
                B3MeshDef meshDef = new()
                {
                    Vertices = (IntPtr)vertexPtr,
                    Indices = (IntPtr)indexPtr,
                    MaterialIndices = IntPtr.Zero,
                    WeldTolerance = desc.WeldTolerance > 0.0f ? desc.WeldTolerance : 0.002f,
                    VertexCount = nativeVertices.Length,
                    TriangleCount = indices.Length / 3,
                    WeldVertices = desc.WeldVertices,
                    UseMedianSplit = desc.UseMedianSplit,
                    IdentifyEdges = desc.IdentifyEdges
                };

                IntPtr mesh = Box3DNative.b3CreateMesh(in meshDef, IntPtr.Zero, 0);
                if (mesh == IntPtr.Zero)
                    throw new InvalidOperationException("Box3D failed to create a valid mesh.");

                return new PhysicsMesh3D(new Box3DPhysicsMesh(mesh, nativeVertices.Length, indices.Length / 3));
            }
        }
    }

    public PhysicsHeightField3D CreateHeightField(PhysicsHeightField3DDesc desc)
    {
        ThrowIfDisposed();
        Box3DNativeLibrary.EnsureLoaded();

        if (desc.CountX < 2)
            throw new ArgumentOutOfRangeException(nameof(desc), "A Physics3D heightfield needs at least two x samples.");

        if (desc.CountZ < 2)
            throw new ArgumentOutOfRangeException(nameof(desc), "A Physics3D heightfield needs at least two z samples.");

        float[] heights = desc.Heights?.ToArray() ?? throw new ArgumentNullException(nameof(desc), "Heightfield heights cannot be null.");
        int heightCount = checked(desc.CountX * desc.CountZ);
        if (heights.Length != heightCount)
            throw new ArgumentOutOfRangeException(nameof(desc), $"Heightfield expected {heightCount} heights but received {heights.Length}.");

        byte[]? materials = desc.MaterialIndices?.ToArray();
        int cellCount = checked((desc.CountX - 1) * (desc.CountZ - 1));
        if (materials is not null && materials.Length != cellCount)
            throw new ArgumentOutOfRangeException(nameof(desc), $"Heightfield expected {cellCount} material indices but received {materials.Length}.");

        Vec3 scale = desc.Scale == Vec3.Zero ? Vec3.One : desc.Scale;
        if (scale.x <= 0.0f || scale.y <= 0.0f || scale.z <= 0.0f)
            throw new ArgumentOutOfRangeException(nameof(desc), "Heightfield scale components must be positive.");

        float minHeight = desc.GlobalMinimumHeight;
        float maxHeight = desc.GlobalMaximumHeight;
        if (maxHeight < minHeight || MathF.Abs(maxHeight - minHeight) <= float.Epsilon)
        {
            minHeight = heights[0];
            maxHeight = heights[0];
            for (int i = 1; i < heights.Length; i++)
            {
                minHeight = MathF.Min(minHeight, heights[i]);
                maxHeight = MathF.Max(maxHeight, heights[i]);
            }
        }

        unsafe
        {
            fixed (float* heightPtr = heights)
            fixed (byte* materialPtr = materials)
            {
                B3HeightFieldDef heightFieldDef = new()
                {
                    Heights = (IntPtr)heightPtr,
                    MaterialIndices = materials is null ? IntPtr.Zero : (IntPtr)materialPtr,
                    Scale = B3Vec3.From(scale),
                    CountX = desc.CountX,
                    CountZ = desc.CountZ,
                    GlobalMinimumHeight = minHeight,
                    GlobalMaximumHeight = maxHeight,
                    ClockwiseWinding = desc.ClockwiseWinding
                };

                IntPtr heightField = Box3DNative.b3CreateHeightField(in heightFieldDef);
                if (heightField == IntPtr.Zero)
                    throw new InvalidOperationException("Box3D failed to create a valid heightfield.");

                return new PhysicsHeightField3D(new Box3DPhysicsHeightField(heightField, desc.CountX, desc.CountZ));
            }
        }
    }

    public Physics3DEvents ConsumeEvents()
    {
        ThrowIfDisposed();
        if (bodyMovedEvents.Count == 0 &&
            contactBeginEvents.Count == 0 &&
            contactEndEvents.Count == 0 &&
            contactHitEvents.Count == 0 &&
            sensorBeginEvents.Count == 0 &&
            sensorEndEvents.Count == 0)
        {
            return Physics3DEvents.Empty;
        }

        Physics3DEvents events = new(
            [.. bodyMovedEvents],
            [.. contactBeginEvents],
            [.. contactEndEvents],
            [.. contactHitEvents],
            [.. sensorBeginEvents],
            [.. sensorEndEvents]);
        bodyMovedEvents.Clear();
        contactBeginEvents.Clear();
        contactEndEvents.Clear();
        contactHitEvents.Clear();
        sensorBeginEvents.Clear();
        sensorEndEvents.Clear();
        return events;
    }

    public Physics3DTransformBinding BindBodyToTransform(PhysicsBody3D body, Action<Transform3D> writeTransform)
    {
        ArgumentNullException.ThrowIfNull(writeTransform);
        return Bind(body, readTransform: null, writeTransform, Physics3DTransformSyncMode.BodyToTransform);
    }

    public Physics3DTransformBinding BindTransformToBody(PhysicsBody3D body, Func<Transform3D> readTransform)
    {
        ArgumentNullException.ThrowIfNull(readTransform);
        return Bind(body, readTransform, writeTransform: null, Physics3DTransformSyncMode.TransformToBody);
    }

    public Physics3DTransformBinding BindTransform(
        PhysicsBody3D body,
        Func<Transform3D> readTransform,
        Action<Transform3D> writeTransform,
        Physics3DTransformSyncMode syncMode)
    {
        ArgumentNullException.ThrowIfNull(readTransform);
        ArgumentNullException.ThrowIfNull(writeTransform);
        return Bind(body, readTransform, writeTransform, syncMode);
    }

    public void UpdateDefaultWorld(in EngineTime time)
    {
        ThrowIfDisposed();
        if (defaultWorld is null)
            return;

        accumulatedSeconds += MathF.Max(0.0f, time.DeltaSeconds);
        int steps = 0;
        while (accumulatedSeconds >= defaultWorld.Config.FixedDeltaTime && steps < 5)
        {
            accumulatedSeconds -= defaultWorld.Config.FixedDeltaTime;
            CopyTransformBindingsToBodies();
            defaultWorld.FixedStep();
            AccumulateDefaultEvents(defaultWorld.ConsumeEvents());
            CopyBodiesToTransformBindings();
            steps++;
        }

        if (steps == 5)
            accumulatedSeconds = MathF.Min(accumulatedSeconds, defaultWorld.Config.FixedDeltaTime);
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        transformBindings.Clear();
        defaultWorld?.Dispose();
        defaultWorld = null;
        bodyMovedEvents.Clear();
        contactBeginEvents.Clear();
        contactEndEvents.Clear();
        contactHitEvents.Clear();
        sensorBeginEvents.Clear();
        sensorEndEvents.Clear();
    }

    private Physics3DTransformBinding Bind(
        PhysicsBody3D body,
        Func<Transform3D>? readTransform,
        Action<Transform3D>? writeTransform,
        Physics3DTransformSyncMode syncMode)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(body);
        Physics3DTransformBinding binding = new(body, readTransform, writeTransform, syncMode, UnbindTransform);
        transformBindings.Add(binding);
        return binding;
    }

    private void UnbindTransform(Physics3DTransformBinding binding)
    {
        transformBindings.Remove(binding);
    }

    private void CopyTransformBindingsToBodies()
    {
        foreach (Physics3DTransformBinding binding in transformBindings)
        {
            if (binding.Enabled &&
                binding.SyncMode == Physics3DTransformSyncMode.TransformToBody &&
                binding.ReadTransform is not null)
            {
                binding.Body.Transform = binding.ReadTransform();
            }
        }
    }

    private void CopyBodiesToTransformBindings()
    {
        foreach (Physics3DTransformBinding binding in transformBindings)
        {
            if (binding.Enabled &&
                binding.SyncMode == Physics3DTransformSyncMode.BodyToTransform &&
                binding.WriteTransform is not null)
            {
                binding.WriteTransform(binding.Body.Transform);
            }
        }
    }

    private void AccumulateDefaultEvents(Physics3DEvents events)
    {
        bodyMovedEvents.AddRange(events.BodyMoved);
        contactBeginEvents.AddRange(events.ContactBegin);
        contactEndEvents.AddRange(events.ContactEnd);
        contactHitEvents.AddRange(events.ContactHit);
        sensorBeginEvents.AddRange(events.SensorBegin);
        sensorEndEvents.AddRange(events.SensorEnd);
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
    }
}

internal sealed class Box3DPhysicsWorld : IPhysicsWorld3DBackend
{
    private static readonly Box3DNative.DrawShapeCallback DrawShapeCallback = DrawShape;
    private static readonly Box3DNative.DrawSegmentCallback DrawSegmentCallback = DrawSegment;
    private static readonly Box3DNative.DrawTransformCallback DrawTransformCallback = DrawTransform;
    private static readonly Box3DNative.DrawPointCallback DrawPointCallback = DrawPoint;
    private static readonly Box3DNative.DrawSphereCallback DrawSphereCallback = DrawSphere;
    private static readonly Box3DNative.DrawCapsuleCallback DrawCapsuleCallback = DrawCapsule;
    private static readonly Box3DNative.DrawBoundsCallback DrawBoundsCallback = DrawBounds;
    private static readonly Box3DNative.DrawBoxCallback DrawBoxCallback = DrawBox;
    private static readonly Box3DNative.DrawStringCallback DrawStringCallback = DrawString;
    private readonly Dictionary<ulong, Box3DPhysicsBody> bodies = [];
    private readonly Dictionary<ulong, Box3DPhysicsShape> shapes = [];
    private readonly Dictionary<ulong, Box3DPhysicsJoint> joints = [];
    private readonly List<PhysicsBodyMoved3DEvent> bodyMovedEvents = [];
    private readonly List<PhysicsContactBegin3DEvent> contactBeginEvents = [];
    private readonly List<PhysicsContactEnd3DEvent> contactEndEvents = [];
    private readonly List<PhysicsContactHit3DEvent> contactHitEvents = [];
    private readonly List<PhysicsSensorBegin3DEvent> sensorBeginEvents = [];
    private readonly List<PhysicsSensorEnd3DEvent> sensorEndEvents = [];
    private bool disposed;

    public Box3DPhysicsWorld(B3WorldId worldId, PhysicsWorld3DConfig config)
    {
        WorldId = worldId;
        Config = config;
    }

    public B3WorldId WorldId { get; }
    public PhysicsWorld3DConfig Config { get; }

    public int WorkerCount
    {
        get
        {
            ThrowIfDisposed();
            return Box3DNative.b3World_GetWorkerCount(WorldId);
        }
        set
        {
            ThrowIfDisposed();
            Box3DNative.b3World_SetWorkerCount(WorldId, value);
        }
    }

    public PhysicsBody3D CreateBody(PhysicsWorld3D owner, PhysicsBody3DDesc desc)
    {
        ThrowIfDisposed();

        B3BodyDef bodyDef = Box3DNative.b3DefaultBodyDef();
        bodyDef.Type = ToNativeBodyType(desc.Type);
        bodyDef.Position = B3Vec3.From(desc.Transform.Position);
        bodyDef.Rotation = B3Quat.From(desc.Transform.Rotation);

        B3BodyId bodyId = Box3DNative.b3CreateBody(WorldId, in bodyDef);
        if (bodyId.IsNull || !Box3DNative.b3Body_IsValid(bodyId))
            throw new InvalidOperationException($"Box3D failed to create a valid {desc.Type} body.");

        Box3DPhysicsBody backend = new(this, bodyId, desc.Type, desc);
        PhysicsBody3D body = new(desc.Type, backend);
        backend.Bind(body);
        bodies[bodyId.Packed] = backend;
        return body;
    }

    public void DestroyBody(PhysicsBody3D body)
    {
        ThrowIfDisposed();

        if (body.Backend is not Box3DPhysicsBody backend || !ReferenceEquals(backend.World, this))
            throw new ArgumentException("The physics body does not belong to this Box3D physics world.", nameof(body));

        backend.Dispose();
    }

    public void RemoveBody(Box3DPhysicsBody body)
    {
        bodies.Remove(body.BodyId.Packed);
    }

    public PhysicsJoint3D CreateParallelJoint(PhysicsWorld3D owner, ParallelJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3ParallelJointDef jointDef = Box3DNative.b3DefaultParallelJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);
        jointDef.Hertz = desc.Hertz;
        jointDef.DampingRatio = desc.DampingRatio;
        jointDef.MaxTorque = desc.MaxTorque;

        B3JointId jointId = Box3DNative.b3CreateParallelJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Parallel, bodyA, bodyB);
    }

    public PhysicsJoint3D CreateDistanceJoint(PhysicsWorld3D owner, DistanceJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3DistanceJointDef jointDef = Box3DNative.b3DefaultDistanceJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);
        if (desc.Length > 0.0f)
            jointDef.Length = desc.Length;

        jointDef.EnableSpring = desc.EnableSpring;
        jointDef.LowerSpringForce = desc.LowerSpringForce;
        jointDef.UpperSpringForce = desc.UpperSpringForce;
        jointDef.Hertz = desc.Hertz;
        jointDef.DampingRatio = desc.DampingRatio;
        jointDef.EnableLimit = desc.EnableLimit;
        if (desc.MinLength > 0.0f)
            jointDef.MinLength = desc.MinLength;

        if (desc.MaxLength > 0.0f)
            jointDef.MaxLength = desc.MaxLength;

        jointDef.EnableMotor = desc.EnableMotor;
        jointDef.MaxMotorForce = desc.MaxMotorForce;
        jointDef.MotorSpeed = desc.MotorSpeed;

        B3JointId jointId = Box3DNative.b3CreateDistanceJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Distance, bodyA, bodyB);
    }

    public PhysicsJoint3D CreateFilterJoint(PhysicsWorld3D owner, FilterJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3FilterJointDef jointDef = Box3DNative.b3DefaultFilterJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);

        B3JointId jointId = Box3DNative.b3CreateFilterJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Filter, bodyA, bodyB);
    }

    public PhysicsJoint3D CreateMotorJoint(PhysicsWorld3D owner, MotorJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3MotorJointDef jointDef = Box3DNative.b3DefaultMotorJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);
        jointDef.LinearVelocity = B3Vec3.From(desc.LinearVelocity);
        jointDef.MaxVelocityForce = desc.MaxVelocityForce;
        jointDef.AngularVelocity = B3Vec3.From(desc.AngularVelocity);
        jointDef.MaxVelocityTorque = desc.MaxVelocityTorque;
        jointDef.LinearHertz = desc.LinearHertz;
        jointDef.LinearDampingRatio = desc.LinearDampingRatio;
        jointDef.MaxSpringForce = desc.MaxSpringForce;
        jointDef.AngularHertz = desc.AngularHertz;
        jointDef.AngularDampingRatio = desc.AngularDampingRatio;
        jointDef.MaxSpringTorque = desc.MaxSpringTorque;

        B3JointId jointId = Box3DNative.b3CreateMotorJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Motor, bodyA, bodyB);
    }

    public PhysicsJoint3D CreatePrismaticJoint(PhysicsWorld3D owner, PrismaticJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3PrismaticJointDef jointDef = Box3DNative.b3DefaultPrismaticJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);
        jointDef.EnableSpring = desc.EnableSpring;
        jointDef.Hertz = desc.Hertz;
        jointDef.DampingRatio = desc.DampingRatio;
        jointDef.TargetTranslation = desc.TargetTranslation;
        jointDef.EnableLimit = desc.EnableLimit;
        jointDef.LowerTranslation = desc.LowerTranslation;
        jointDef.UpperTranslation = desc.UpperTranslation;
        jointDef.EnableMotor = desc.EnableMotor;
        jointDef.MaxMotorForce = desc.MaxMotorForce;
        jointDef.MotorSpeed = desc.MotorSpeed;

        B3JointId jointId = Box3DNative.b3CreatePrismaticJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Prismatic, bodyA, bodyB);
    }

    public PhysicsJoint3D CreateRevoluteJoint(PhysicsWorld3D owner, RevoluteJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3RevoluteJointDef jointDef = Box3DNative.b3DefaultRevoluteJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);
        jointDef.TargetAngle = desc.TargetAngle;
        jointDef.EnableSpring = desc.EnableSpring;
        jointDef.Hertz = desc.Hertz;
        jointDef.DampingRatio = desc.DampingRatio;
        jointDef.EnableLimit = desc.EnableLimit;
        jointDef.LowerAngle = desc.LowerAngle;
        jointDef.UpperAngle = desc.UpperAngle;
        jointDef.EnableMotor = desc.EnableMotor;
        jointDef.MaxMotorTorque = desc.MaxMotorTorque;
        jointDef.MotorSpeed = desc.MotorSpeed;

        B3JointId jointId = Box3DNative.b3CreateRevoluteJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Revolute, bodyA, bodyB);
    }

    public PhysicsJoint3D CreateSphericalJoint(PhysicsWorld3D owner, SphericalJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3SphericalJointDef jointDef = Box3DNative.b3DefaultSphericalJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);
        jointDef.EnableSpring = desc.EnableSpring;
        jointDef.Hertz = desc.Hertz;
        jointDef.DampingRatio = desc.DampingRatio;
        jointDef.TargetRotation = B3Quat.From(desc.TargetRotation.LengthSquared > 0.0f ? desc.TargetRotation.Normalized : Quat.Identity);
        jointDef.EnableConeLimit = desc.EnableConeLimit;
        jointDef.ConeAngle = desc.ConeAngle;
        jointDef.EnableTwistLimit = desc.EnableTwistLimit;
        jointDef.LowerTwistAngle = desc.LowerTwistAngle;
        jointDef.UpperTwistAngle = desc.UpperTwistAngle;
        jointDef.EnableMotor = desc.EnableMotor;
        jointDef.MaxMotorTorque = desc.MaxMotorTorque;
        jointDef.MotorVelocity = B3Vec3.From(desc.MotorVelocity);

        B3JointId jointId = Box3DNative.b3CreateSphericalJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Spherical, bodyA, bodyB);
    }

    public PhysicsJoint3D CreateWeldJoint(PhysicsWorld3D owner, WeldJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3WeldJointDef jointDef = Box3DNative.b3DefaultWeldJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);
        jointDef.LinearHertz = desc.LinearHertz;
        jointDef.AngularHertz = desc.AngularHertz;
        jointDef.LinearDampingRatio = desc.LinearDampingRatio;
        jointDef.AngularDampingRatio = desc.AngularDampingRatio;

        B3JointId jointId = Box3DNative.b3CreateWeldJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Weld, bodyA, bodyB);
    }

    public PhysicsJoint3D CreateWheelJoint(PhysicsWorld3D owner, WheelJoint3DDesc desc)
    {
        ThrowIfDisposed();
        (Box3DPhysicsBody bodyA, Box3DPhysicsBody bodyB) = GetJointBodies(desc.Base);
        B3WheelJointDef jointDef = Box3DNative.b3DefaultWheelJointDef();
        jointDef.Base = CreateJointDef(desc.Base, bodyA, bodyB, jointDef.Base);
        jointDef.EnableSuspensionSpring = desc.EnableSuspensionSpring;
        jointDef.SuspensionHertz = desc.SuspensionHertz;
        jointDef.SuspensionDampingRatio = desc.SuspensionDampingRatio;
        jointDef.EnableSuspensionLimit = desc.EnableSuspensionLimit;
        jointDef.LowerSuspensionLimit = desc.LowerSuspensionLimit;
        jointDef.UpperSuspensionLimit = desc.UpperSuspensionLimit;
        jointDef.EnableSpinMotor = desc.EnableSpinMotor;
        jointDef.MaxSpinTorque = desc.MaxSpinTorque;
        jointDef.SpinSpeed = desc.SpinSpeed;
        jointDef.EnableSteering = desc.EnableSteering;
        jointDef.SteeringHertz = desc.SteeringHertz;
        jointDef.SteeringDampingRatio = desc.SteeringDampingRatio;
        jointDef.TargetSteeringAngle = desc.TargetSteeringAngle;
        jointDef.MaxSteeringTorque = desc.MaxSteeringTorque;
        jointDef.EnableSteeringLimit = desc.EnableSteeringLimit;
        jointDef.LowerSteeringLimit = desc.LowerSteeringLimit;
        jointDef.UpperSteeringLimit = desc.UpperSteeringLimit;

        B3JointId jointId = Box3DNative.b3CreateWheelJoint(WorldId, in jointDef);
        return TrackJoint(jointId, PhysicsJoint3DType.Wheel, bodyA, bodyB);
    }

    public void RemoveJoint(Box3DPhysicsJoint joint)
    {
        joints.Remove(joint.JointId.Packed);
    }

    public void RegisterShape(Box3DPhysicsShape shape)
    {
        shapes[shape.ShapeId.Packed] = shape;
    }

    public void RemoveShape(Box3DPhysicsShape shape)
    {
        shapes.Remove(shape.ShapeId.Packed);
    }

    public void DebugDraw(in PhysicsDebugDraw3DCallbacks callbacks, in PhysicsDebugDraw3DOptions options)
    {
        ThrowIfDisposed();
        PhysicsDebugDraw3DOptions normalized = options.Normalize();
        B3DebugDraw draw = Box3DNative.b3DefaultDebugDraw();
        draw.DrawShapeFcn = Marshal.GetFunctionPointerForDelegate(DrawShapeCallback);
        draw.DrawSegmentFcn = Marshal.GetFunctionPointerForDelegate(DrawSegmentCallback);
        draw.DrawTransformFcn = Marshal.GetFunctionPointerForDelegate(DrawTransformCallback);
        draw.DrawPointFcn = Marshal.GetFunctionPointerForDelegate(DrawPointCallback);
        draw.DrawSphereFcn = Marshal.GetFunctionPointerForDelegate(DrawSphereCallback);
        draw.DrawCapsuleFcn = Marshal.GetFunctionPointerForDelegate(DrawCapsuleCallback);
        draw.DrawBoundsFcn = Marshal.GetFunctionPointerForDelegate(DrawBoundsCallback);
        draw.DrawBoxFcn = Marshal.GetFunctionPointerForDelegate(DrawBoxCallback);
        draw.DrawStringFcn = Marshal.GetFunctionPointerForDelegate(DrawStringCallback);
        draw.DrawingBounds = new B3Aabb
        {
            LowerBound = B3Vec3.From(normalized.BoundsMin),
            UpperBound = B3Vec3.From(normalized.BoundsMax)
        };
        draw.ForceScale = normalized.ForceScale;
        draw.JointScale = normalized.JointScale;
        draw.DrawShapes = normalized.DrawShapes;
        draw.DrawJoints = normalized.DrawJoints;
        draw.DrawJointExtras = normalized.DrawJointExtras;
        draw.DrawBounds = normalized.DrawBounds;
        draw.DrawMass = normalized.DrawMass;
        draw.DrawBodyNames = normalized.DrawBodyNames;
        draw.DrawContacts = normalized.DrawContacts;
        draw.DrawAnchorA = normalized.DrawAnchorA;
        draw.DrawGraphColors = normalized.DrawGraphColors;
        draw.DrawContactFeatures = normalized.DrawContactFeatures;
        draw.DrawContactNormals = normalized.DrawContactNormals;
        draw.DrawContactForces = normalized.DrawContactForces;
        draw.DrawFrictionForces = normalized.DrawFrictionForces;
        draw.DrawIslands = normalized.DrawIslands;

        GCHandle handle = GCHandle.Alloc(new DebugDrawContext(callbacks));
        try
        {
            draw.Context = GCHandle.ToIntPtr(handle);
            Box3DNative.b3World_Draw(WorldId, ref draw, ulong.MaxValue);
        }
        finally
        {
            handle.Free();
        }
    }

    public void StartRecording(PhysicsRecording3D recording)
    {
        ThrowIfDisposed();
        if (recording.Backend is not Box3DPhysicsRecording backend)
            throw new ArgumentException("The physics recording was not created by the Box3D backend.", nameof(recording));

        Box3DNative.b3World_StartRecording(WorldId, backend.Recording);
    }

    public void StopRecording()
    {
        ThrowIfDisposed();
        Box3DNative.b3World_StopRecording(WorldId);
    }

    public void Step(float deltaTime, int subSteps)
    {
        ThrowIfDisposed();
        Box3DNative.b3World_Step(WorldId, deltaTime, subSteps);
        CopyBodyMoveEvents();
        CopyContactEvents();
        CopySensorEvents();
    }

    public Physics3DEvents ConsumeEvents()
    {
        ThrowIfDisposed();
        if (bodyMovedEvents.Count == 0 &&
            contactBeginEvents.Count == 0 &&
            contactEndEvents.Count == 0 &&
            contactHitEvents.Count == 0 &&
            sensorBeginEvents.Count == 0 &&
            sensorEndEvents.Count == 0)
        {
            return Physics3DEvents.Empty;
        }

        Physics3DEvents events = new(
            [.. bodyMovedEvents],
            [.. contactBeginEvents],
            [.. contactEndEvents],
            [.. contactHitEvents],
            [.. sensorBeginEvents],
            [.. sensorEndEvents]);
        bodyMovedEvents.Clear();
        contactBeginEvents.Clear();
        contactEndEvents.Clear();
        contactHitEvents.Clear();
        sensorBeginEvents.Clear();
        sensorEndEvents.Clear();
        return events;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        foreach (Box3DPhysicsBody body in bodies.Values)
            body.InvalidateFromWorldDestroy();
        foreach (Box3DPhysicsJoint joint in joints.Values)
            joint.InvalidateFromWorldDestroy();
        bodies.Clear();
        shapes.Clear();
        joints.Clear();
        if (!WorldId.IsNull)
            Box3DNative.b3DestroyWorld(WorldId);
    }

    private unsafe void CopyBodyMoveEvents()
    {
        bodyMovedEvents.Clear();
        B3BodyEvents events = Box3DNative.b3World_GetBodyEvents(WorldId);
        if (events.MoveEvents == IntPtr.Zero || events.MoveCount <= 0)
            return;

        B3BodyMoveEvent* moves = (B3BodyMoveEvent*)events.MoveEvents;
        for (int i = 0; i < events.MoveCount; i++)
        {
            B3BodyMoveEvent move = moves[i];
            if (bodies.TryGetValue(move.BodyId.Packed, out Box3DPhysicsBody? body) && body.ManagedBody is not null)
            {
                bodyMovedEvents.Add(new PhysicsBodyMoved3DEvent
                {
                    Body = body.ManagedBody,
                    Transform = move.Transform.ToTransform3D()
                });
            }
        }
    }

    private unsafe void CopyContactEvents()
    {
        contactBeginEvents.Clear();
        contactEndEvents.Clear();
        contactHitEvents.Clear();

        B3ContactEvents events = Box3DNative.b3World_GetContactEvents(WorldId);
        if (events.BeginEvents != IntPtr.Zero && events.BeginCount > 0)
        {
            B3ContactBeginTouchEvent* beginEvents = (B3ContactBeginTouchEvent*)events.BeginEvents;
            for (int i = 0; i < events.BeginCount; i++)
            {
                if (TryGetShapePair(beginEvents[i].ShapeIdA, beginEvents[i].ShapeIdB, out Box3DPhysicsShape? a, out Box3DPhysicsShape? b))
                {
                    contactBeginEvents.Add(new PhysicsContactBegin3DEvent
                    {
                        BodyA = a!.Body.ManagedBody!,
                        BodyB = b!.Body.ManagedBody!,
                        ShapeA = a.ManagedShape!,
                        ShapeB = b.ManagedShape!
                    });
                }
            }
        }

        if (events.EndEvents != IntPtr.Zero && events.EndCount > 0)
        {
            B3ContactEndTouchEvent* endEvents = (B3ContactEndTouchEvent*)events.EndEvents;
            for (int i = 0; i < events.EndCount; i++)
            {
                if (TryGetShapePair(endEvents[i].ShapeIdA, endEvents[i].ShapeIdB, out Box3DPhysicsShape? a, out Box3DPhysicsShape? b))
                {
                    contactEndEvents.Add(new PhysicsContactEnd3DEvent
                    {
                        BodyA = a!.Body.ManagedBody!,
                        BodyB = b!.Body.ManagedBody!,
                        ShapeA = a.ManagedShape!,
                        ShapeB = b.ManagedShape!
                    });
                }
            }
        }

        if (events.HitEvents != IntPtr.Zero && events.HitCount > 0)
        {
            B3ContactHitEvent* hitEvents = (B3ContactHitEvent*)events.HitEvents;
            for (int i = 0; i < events.HitCount; i++)
            {
                B3ContactHitEvent hit = hitEvents[i];
                if (TryGetShapePair(hit.ShapeIdA, hit.ShapeIdB, out Box3DPhysicsShape? a, out Box3DPhysicsShape? b))
                {
                    contactHitEvents.Add(new PhysicsContactHit3DEvent
                    {
                        BodyA = a!.Body.ManagedBody!,
                        BodyB = b!.Body.ManagedBody!,
                        ShapeA = a.ManagedShape!,
                        ShapeB = b.ManagedShape!,
                        Point = hit.Point.ToVec3(),
                        Normal = hit.Normal.ToVec3(),
                        ApproachSpeed = hit.ApproachSpeed
                    });
                }
            }
        }
    }

    private unsafe void CopySensorEvents()
    {
        sensorBeginEvents.Clear();
        sensorEndEvents.Clear();

        B3SensorEvents events = Box3DNative.b3World_GetSensorEvents(WorldId);
        if (events.BeginEvents != IntPtr.Zero && events.BeginCount > 0)
        {
            B3SensorBeginTouchEvent* beginEvents = (B3SensorBeginTouchEvent*)events.BeginEvents;
            for (int i = 0; i < events.BeginCount; i++)
            {
                if (TryGetShapePair(beginEvents[i].SensorShapeId, beginEvents[i].VisitorShapeId, out Box3DPhysicsShape? sensor, out Box3DPhysicsShape? visitor))
                {
                    sensorBeginEvents.Add(new PhysicsSensorBegin3DEvent
                    {
                        SensorBody = sensor!.Body.ManagedBody!,
                        VisitorBody = visitor!.Body.ManagedBody!,
                        SensorShape = sensor.ManagedShape!,
                        VisitorShape = visitor.ManagedShape!
                    });
                }
            }
        }

        if (events.EndEvents != IntPtr.Zero && events.EndCount > 0)
        {
            B3SensorEndTouchEvent* endEvents = (B3SensorEndTouchEvent*)events.EndEvents;
            for (int i = 0; i < events.EndCount; i++)
            {
                if (TryGetShapePair(endEvents[i].SensorShapeId, endEvents[i].VisitorShapeId, out Box3DPhysicsShape? sensor, out Box3DPhysicsShape? visitor))
                {
                    sensorEndEvents.Add(new PhysicsSensorEnd3DEvent
                    {
                        SensorBody = sensor!.Body.ManagedBody!,
                        VisitorBody = visitor!.Body.ManagedBody!,
                        SensorShape = sensor.ManagedShape!,
                        VisitorShape = visitor.ManagedShape!
                    });
                }
            }
        }
    }

    private bool TryGetShapePair(B3ShapeId shapeIdA, B3ShapeId shapeIdB, out Box3DPhysicsShape? shapeA, out Box3DPhysicsShape? shapeB)
    {
        shapeA = null;
        shapeB = null;
        return shapes.TryGetValue(shapeIdA.Packed, out shapeA) &&
            shapes.TryGetValue(shapeIdB.Packed, out shapeB) &&
            shapeA.ManagedShape is not null &&
            shapeB.ManagedShape is not null &&
            shapeA.Body.ManagedBody is not null &&
            shapeB.Body.ManagedBody is not null;
    }

    private (Box3DPhysicsBody BodyA, Box3DPhysicsBody BodyB) GetJointBodies(PhysicsJoint3DBaseDesc desc)
    {
        if (desc.BodyA?.Backend is not Box3DPhysicsBody bodyA || !ReferenceEquals(bodyA.World, this))
            throw new ArgumentException("Joint body A does not belong to this Box3D physics world.", nameof(desc));

        if (desc.BodyB?.Backend is not Box3DPhysicsBody bodyB || !ReferenceEquals(bodyB.World, this))
            throw new ArgumentException("Joint body B does not belong to this Box3D physics world.", nameof(desc));

        if (ReferenceEquals(bodyA, bodyB))
            throw new ArgumentException("A Physics3D joint requires two distinct bodies.", nameof(desc));

        return (bodyA, bodyB);
    }

    private static B3JointDef CreateJointDef(
        PhysicsJoint3DBaseDesc desc,
        Box3DPhysicsBody bodyA,
        Box3DPhysicsBody bodyB,
        B3JointDef defaults)
    {
        defaults.BodyIdA = bodyA.BodyId;
        defaults.BodyIdB = bodyB.BodyId;
        defaults.LocalFrameA = B3Transform.From(NormalizeJointFrame(desc.LocalFrameA));
        defaults.LocalFrameB = B3Transform.From(NormalizeJointFrame(desc.LocalFrameB));
        defaults.ForceThreshold = desc.ForceThreshold;
        defaults.TorqueThreshold = desc.TorqueThreshold;
        if (desc.ConstraintHertz > 0.0f)
            defaults.ConstraintHertz = desc.ConstraintHertz;

        if (desc.ConstraintDampingRatio > 0.0f)
            defaults.ConstraintDampingRatio = desc.ConstraintDampingRatio;

        if (desc.DrawScale > 0.0f)
            defaults.DrawScale = desc.DrawScale;

        defaults.CollideConnected = desc.CollideConnected;
        return defaults;
    }

    private static Transform3D NormalizeJointFrame(Transform3D frame)
    {
        Quat rotation = frame.Rotation.LengthSquared > 0.0f ? frame.Rotation.Normalized : Quat.Identity;
        Vec3 scale = frame.Scale == Vec3.Zero ? Vec3.One : frame.Scale;
        return new Transform3D(frame.Position, rotation, scale);
    }

    private PhysicsJoint3D TrackJoint(
        B3JointId jointId,
        PhysicsJoint3DType type,
        Box3DPhysicsBody bodyA,
        Box3DPhysicsBody bodyB)
    {
        if (jointId.IsNull || !Box3DNative.b3Joint_IsValid(jointId))
            throw new InvalidOperationException("Box3D failed to create a valid joint.");

        Box3DPhysicsJoint backend = new(this, jointId);
        joints[jointId.Packed] = backend;
        return new PhysicsJoint3D(type, bodyA.ManagedBody!, bodyB.ManagedBody!, backend);
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
    }

    private static B3BodyType ToNativeBodyType(PhysicsBodyType3D type)
    {
        return type switch
        {
            PhysicsBodyType3D.Static => B3BodyType.Static,
            PhysicsBodyType3D.Kinematic => B3BodyType.Kinematic,
            PhysicsBodyType3D.Dynamic => B3BodyType.Dynamic,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown physics body type.")
        };
    }

    private static bool DrawShape(IntPtr userShape, B3Transform transform, uint color, IntPtr context)
    {
        DebugDrawContext? drawContext = GetDebugDrawContext(context);
        return drawContext?.Callbacks.DrawShape?.Invoke(userShape, transform.ToTransform3D(), color) ?? true;
    }

    private static void DrawSegment(B3Vec3 p1, B3Vec3 p2, uint color, IntPtr context)
    {
        GetDebugDrawContext(context)?.Callbacks.DrawSegment?.Invoke(p1.ToVec3(), p2.ToVec3(), color);
    }

    private static void DrawTransform(B3Transform transform, IntPtr context)
    {
        GetDebugDrawContext(context)?.Callbacks.DrawTransform?.Invoke(transform.ToTransform3D());
    }

    private static void DrawPoint(B3Vec3 p, float size, uint color, IntPtr context)
    {
        GetDebugDrawContext(context)?.Callbacks.DrawPoint?.Invoke(p.ToVec3(), size, color);
    }

    private static void DrawSphere(B3Vec3 p, float radius, uint color, float alpha, IntPtr context)
    {
        GetDebugDrawContext(context)?.Callbacks.DrawSphere?.Invoke(p.ToVec3(), radius, color, alpha);
    }

    private static void DrawCapsule(B3Vec3 p1, B3Vec3 p2, float radius, uint color, float alpha, IntPtr context)
    {
        GetDebugDrawContext(context)?.Callbacks.DrawCapsule?.Invoke(p1.ToVec3(), p2.ToVec3(), radius, color, alpha);
    }

    private static void DrawBounds(B3Aabb aabb, uint color, IntPtr context)
    {
        GetDebugDrawContext(context)?.Callbacks.DrawBounds?.Invoke(aabb.LowerBound.ToVec3(), aabb.UpperBound.ToVec3(), color);
    }

    private static void DrawBox(B3Vec3 extents, B3Transform transform, uint color, IntPtr context)
    {
        GetDebugDrawContext(context)?.Callbacks.DrawBox?.Invoke(extents.ToVec3(), transform.ToTransform3D(), color);
    }

    private static void DrawString(B3Vec3 p, IntPtr text, uint color, IntPtr context)
    {
        string value = text == IntPtr.Zero ? string.Empty : Marshal.PtrToStringUTF8(text) ?? string.Empty;
        GetDebugDrawContext(context)?.Callbacks.DrawString?.Invoke(p.ToVec3(), value, color);
    }

    private static DebugDrawContext? GetDebugDrawContext(IntPtr context)
    {
        if (context == IntPtr.Zero)
            return null;

        GCHandle handle = GCHandle.FromIntPtr(context);
        return handle.Target as DebugDrawContext;
    }

    private sealed class DebugDrawContext(PhysicsDebugDraw3DCallbacks callbacks)
    {
        public PhysicsDebugDraw3DCallbacks Callbacks { get; } = callbacks;
    }
}

internal sealed class Box3DPhysicsBody : IPhysicsBody3DBackend
{
    private readonly List<Box3DPhysicsShape> shapes = [];
    private bool disposed;

    public Box3DPhysicsBody(Box3DPhysicsWorld world, B3BodyId bodyId, PhysicsBodyType3D type, PhysicsBody3DDesc desc)
    {
        World = world;
        BodyId = bodyId;
        Type = type;
        EnableContactEvents = desc.EnableContactEvents;
        EnableSensorEvents = desc.EnableSensorEvents;
        EnableHitEvents = desc.EnableHitEvents;
        IsSensor = desc.IsSensor;
    }

    public Box3DPhysicsWorld World { get; }
    public B3BodyId BodyId { get; }
    public PhysicsBodyType3D Type { get; }
    public bool EnableContactEvents { get; }
    public bool EnableSensorEvents { get; }
    public bool EnableHitEvents { get; }
    public bool IsSensor { get; }
    public PhysicsBody3D? ManagedBody { get; private set; }

    public Transform3D Transform
    {
        get
        {
            ThrowIfDisposed();
            return Box3DNative.b3Body_GetTransform(BodyId).ToTransform3D();
        }
        set
        {
            ThrowIfDisposed();
            Box3DNative.b3Body_SetTransform(BodyId, B3Vec3.From(value.Position), B3Quat.From(value.Rotation));
        }
    }

    public Vec3 LinearVelocity
    {
        get
        {
            ThrowIfDisposed();
            return Box3DNative.b3Body_GetLinearVelocity(BodyId).ToVec3();
        }
        set
        {
            ThrowIfDisposed();
            Box3DNative.b3Body_SetLinearVelocity(BodyId, B3Vec3.From(value));
        }
    }

    public Vec3 AngularVelocity
    {
        get
        {
            ThrowIfDisposed();
            return Box3DNative.b3Body_GetAngularVelocity(BodyId).ToVec3();
        }
        set
        {
            ThrowIfDisposed();
            Box3DNative.b3Body_SetAngularVelocity(BodyId, B3Vec3.From(value));
        }
    }

    public void Bind(PhysicsBody3D body)
    {
        ManagedBody = body;
    }

    public PhysicsShape3D AddBox(PhysicsBody3D owner, BoxShape3DDesc desc)
    {
        ThrowIfDisposed();
        if (desc.HalfExtents.x <= 0.0f || desc.HalfExtents.y <= 0.0f || desc.HalfExtents.z <= 0.0f)
            throw new ArgumentOutOfRangeException(nameof(desc), "Box half extents must all be greater than zero.");

        B3ShapeDef shapeDef = CreateShapeDef(desc.Material, desc.Density, desc.Filter);
        unsafe
        {
            B3BoxHull hull = Box3DNative.b3MakeBoxHull(desc.HalfExtents.x, desc.HalfExtents.y, desc.HalfExtents.z);
            B3ShapeId shapeId = Box3DNative.b3CreateHullShape(BodyId, in shapeDef, &hull.Base);
            return TrackShape(shapeId);
        }
    }

    public PhysicsShape3D AddSphere(PhysicsBody3D owner, SphereShape3DDesc desc)
    {
        ThrowIfDisposed();
        if (desc.Radius <= 0.0f)
            throw new ArgumentOutOfRangeException(nameof(desc), "Sphere radius must be greater than zero.");

        B3ShapeDef shapeDef = CreateShapeDef(desc.Material, desc.Density, desc.Filter);
        B3Sphere sphere = new()
        {
            Center = B3Vec3.From(desc.LocalCenter),
            Radius = desc.Radius
        };
        B3ShapeId shapeId = Box3DNative.b3CreateSphereShape(BodyId, in shapeDef, in sphere);
        return TrackShape(shapeId);
    }

    public PhysicsShape3D AddCapsule(PhysicsBody3D owner, CapsuleShape3DDesc desc)
    {
        ThrowIfDisposed();
        if (desc.Radius <= 0.0f)
            throw new ArgumentOutOfRangeException(nameof(desc), "Capsule radius must be greater than zero.");

        B3ShapeDef shapeDef = CreateShapeDef(desc.Material, desc.Density, desc.Filter);
        B3Capsule capsule = new()
        {
            Center1 = B3Vec3.From(desc.LocalPointA),
            Center2 = B3Vec3.From(desc.LocalPointB),
            Radius = desc.Radius
        };
        B3ShapeId shapeId = Box3DNative.b3CreateCapsuleShape(BodyId, in shapeDef, in capsule);
        return TrackShape(shapeId);
    }

    public PhysicsShape3D AddMesh(PhysicsBody3D owner, MeshShape3DDesc desc)
    {
        ThrowIfDisposed();
        if (desc.Mesh is null)
            throw new ArgumentNullException(nameof(desc), "Mesh shape descriptor requires a mesh.");

        if (desc.Mesh.Backend is not Box3DPhysicsMesh mesh)
            throw new ArgumentException("The mesh was not created by the active Box3D Physics3D backend.", nameof(desc));

        if (mesh.Mesh == IntPtr.Zero)
            throw new ObjectDisposedException(nameof(desc.Mesh), "Cannot attach a disposed Physics3D mesh.");

        Vec3 scale = desc.Scale == Vec3.Zero ? Vec3.One : desc.Scale;
        if (MathF.Abs(scale.x) < 0.01f || MathF.Abs(scale.y) < 0.01f || MathF.Abs(scale.z) < 0.01f)
            throw new ArgumentOutOfRangeException(nameof(desc), "Mesh shape scale components must have magnitude of at least 0.01.");

        B3ShapeDef shapeDef = CreateShapeDef(desc.Material, desc.Density, desc.Filter);
        B3ShapeId shapeId = Box3DNative.b3CreateMeshShape(BodyId, in shapeDef, mesh.Mesh, B3Vec3.From(scale));
        return TrackShape(shapeId, desc.Mesh);
    }

    public PhysicsShape3D AddHeightField(PhysicsBody3D owner, HeightFieldShape3DDesc desc)
    {
        ThrowIfDisposed();
        if (desc.HeightField is null)
            throw new ArgumentNullException(nameof(desc), "Heightfield shape descriptor requires a heightfield.");

        if (desc.HeightField.Backend is not Box3DPhysicsHeightField heightField)
            throw new ArgumentException("The heightfield was not created by the active Box3D Physics3D backend.", nameof(desc));

        if (heightField.HeightField == IntPtr.Zero)
            throw new ObjectDisposedException(nameof(desc.HeightField), "Cannot attach a disposed Physics3D heightfield.");

        B3ShapeDef shapeDef = CreateShapeDef(desc.Material, desc.Density, desc.Filter);
        B3ShapeId shapeId = Box3DNative.b3CreateHeightFieldShape(BodyId, in shapeDef, heightField.HeightField);
        return TrackShape(shapeId, heightField: desc.HeightField);
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        foreach (Box3DPhysicsShape shape in shapes)
            shape.InvalidateFromOwnerDestroy();
        shapes.Clear();
        World.RemoveBody(this);
        if (!BodyId.IsNull && Box3DNative.b3Body_IsValid(BodyId))
            Box3DNative.b3DestroyBody(BodyId);
    }

    public void InvalidateFromWorldDestroy()
    {
        if (disposed)
            return;

        disposed = true;
        foreach (Box3DPhysicsShape shape in shapes)
            shape.InvalidateFromOwnerDestroy();
        shapes.Clear();
    }

    private PhysicsShape3D TrackShape(B3ShapeId shapeId, PhysicsMesh3D? mesh = null, PhysicsHeightField3D? heightField = null)
    {
        if (shapeId.IsNull || !Box3DNative.b3Shape_IsValid(shapeId))
            throw new InvalidOperationException("Box3D failed to create a valid shape.");

        Box3DPhysicsShape backend = new(World, this, shapeId, mesh, heightField);
        PhysicsShape3D shape = new(backend);
        backend.Bind(shape);
        shapes.Add(backend);
        World.RegisterShape(backend);
        return shape;
    }

    private B3ShapeDef CreateShapeDef(PhysicsMaterial3D material, float density, PhysicsCollisionFilter3D filter)
    {
        B3ShapeDef shapeDef = Box3DNative.b3DefaultShapeDef();
        shapeDef.Density = density > 0.0f ? density : material.Density;
        shapeDef.BaseMaterial.Friction = material.Friction;
        shapeDef.BaseMaterial.Restitution = material.Restitution;
        shapeDef.Filter = ToNativeFilter(filter);
        shapeDef.IsSensor = IsSensor;
        shapeDef.EnableSensorEvents = IsSensor || EnableSensorEvents;
        shapeDef.EnableContactEvents = EnableContactEvents;
        shapeDef.EnableHitEvents = EnableHitEvents;
        return shapeDef;
    }

    private static B3Filter ToNativeFilter(PhysicsCollisionFilter3D filter)
    {
        PhysicsCollisionFilter3D normalized = filter.Normalize();
        return new B3Filter
        {
            CategoryBits = LayerToBit(normalized.Layer),
            MaskBits = MaskToBits(normalized.CollidesWith),
            GroupIndex = 0
        };
    }

    private static ulong LayerToBit(CollisionLayer layer)
    {
        int bit = (int)layer;
        return bit is >= 0 and < 64 ? 1UL << bit : 0UL;
    }

    private static ulong MaskToBits(int layerMask)
    {
        ulong mask = 0UL;
        foreach (CollisionLayer layer in Enum.GetValues<CollisionLayer>())
        {
            int bit = (int)layer;
            if (bit is >= 0 and < 31 && (layerMask & (1 << bit)) != 0)
                mask |= 1UL << bit;
        }

        return mask != 0UL ? mask : ulong.MaxValue;
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
    }
}

internal sealed class Box3DPhysicsShape : IPhysicsShape3DBackend
{
    private bool disposed;

    public Box3DPhysicsShape(
        Box3DPhysicsWorld world,
        Box3DPhysicsBody body,
        B3ShapeId shapeId,
        PhysicsMesh3D? mesh,
        PhysicsHeightField3D? heightField)
    {
        World = world;
        Body = body;
        ShapeId = shapeId;
        Mesh = mesh;
        HeightField = heightField;
    }

    public Box3DPhysicsWorld World { get; }
    public Box3DPhysicsBody Body { get; }
    public B3ShapeId ShapeId { get; }
    public PhysicsMesh3D? Mesh { get; }
    public PhysicsHeightField3D? HeightField { get; }
    public PhysicsShape3D? ManagedShape { get; private set; }

    public void Bind(PhysicsShape3D shape)
    {
        ManagedShape = shape;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        World.RemoveShape(this);
        if (!ShapeId.IsNull && Box3DNative.b3Shape_IsValid(ShapeId))
            Box3DNative.b3DestroyShape(ShapeId, updateBodyMass: true);
    }

    public void InvalidateFromOwnerDestroy()
    {
        disposed = true;
        World.RemoveShape(this);
    }
}

internal sealed class Box3DPhysicsMesh : IPhysicsMesh3DBackend
{
    private bool disposed;

    public Box3DPhysicsMesh(IntPtr mesh, int vertexCount, int triangleCount)
    {
        Mesh = mesh;
        VertexCount = vertexCount;
        TriangleCount = triangleCount;
    }

    public IntPtr Mesh { get; private set; }
    public int VertexCount { get; }
    public int TriangleCount { get; }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        if (Mesh != IntPtr.Zero)
        {
            Box3DNative.b3DestroyMesh(Mesh);
            Mesh = IntPtr.Zero;
        }
    }
}

internal sealed class Box3DPhysicsHeightField : IPhysicsHeightField3DBackend
{
    private bool disposed;

    public Box3DPhysicsHeightField(IntPtr heightField, int countX, int countZ)
    {
        HeightField = heightField;
        CountX = countX;
        CountZ = countZ;
        CellCount = (countX - 1) * (countZ - 1);
    }

    public IntPtr HeightField { get; private set; }
    public int CountX { get; }
    public int CountZ { get; }
    public int CellCount { get; }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        if (HeightField != IntPtr.Zero)
        {
            Box3DNative.b3DestroyHeightField(HeightField);
            HeightField = IntPtr.Zero;
        }
    }
}

internal sealed class Box3DPhysicsJoint : IPhysicsJoint3DBackend
{
    private bool disposed;

    public Box3DPhysicsJoint(Box3DPhysicsWorld world, B3JointId jointId)
    {
        World = world;
        JointId = jointId;
    }

    public Box3DPhysicsWorld World { get; }
    public B3JointId JointId { get; }

    public Vec3 ConstraintForce
    {
        get
        {
            ThrowIfDisposed();
            return Box3DNative.b3Joint_GetConstraintForce(JointId).ToVec3();
        }
    }

    public Vec3 ConstraintTorque
    {
        get
        {
            ThrowIfDisposed();
            return Box3DNative.b3Joint_GetConstraintTorque(JointId).ToVec3();
        }
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        World.RemoveJoint(this);
        if (!JointId.IsNull && Box3DNative.b3Joint_IsValid(JointId))
            Box3DNative.b3DestroyJoint(JointId, wakeAttached: true);
    }

    public void InvalidateFromWorldDestroy()
    {
        disposed = true;
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
    }
}

internal sealed class Box3DPhysicsRecording : IPhysicsRecording3DBackend
{
    private bool disposed;

    public Box3DPhysicsRecording(IntPtr recording)
    {
        Recording = recording;
    }

    public IntPtr Recording { get; private set; }

    public int Size
    {
        get
        {
            ThrowIfDisposed();
            return Box3DNative.b3Recording_GetSize(Recording);
        }
    }

    public byte[] ToArray()
    {
        ThrowIfDisposed();
        int size = Size;
        if (size <= 0)
            return [];

        IntPtr data = Box3DNative.b3Recording_GetData(Recording);
        if (data == IntPtr.Zero)
            return [];

        byte[] bytes = new byte[size];
        Marshal.Copy(data, bytes, 0, size);
        return bytes;
    }

    public bool Save(string path)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Box3DNative.b3SaveRecordingToFile(Recording, path);
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        if (Recording != IntPtr.Zero)
        {
            Box3DNative.b3DestroyRecording(Recording);
            Recording = IntPtr.Zero;
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
    }
}
