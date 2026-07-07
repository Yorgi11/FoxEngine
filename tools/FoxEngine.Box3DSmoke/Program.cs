using FoxEngine.Collision;
using FoxEngine.Contracts.Collision;
using FoxEngine.Physics3D;
using FoxEngine.Runtime;
using FoxEngine.Types;

using PhysicsWorld3D world = Physics3D.CreateWorld(PhysicsWorld3DConfig.Default);

PhysicsBody3D floor = world.CreateBody(new PhysicsBody3DDesc
{
    Type = PhysicsBodyType3D.Static,
    Transform = new Transform3D(new Vec3(0.0f, 0.0f, 0.0f), Quat.Identity, Vec3.One),
    EnableContactEvents = true,
    EnableHitEvents = true
});

floor.AddBox(new BoxShape3DDesc
{
    HalfExtents = new Vec3(10.0f, 0.5f, 10.0f),
    Density = 0.0f,
    Material = PhysicsMaterial3D.Default
});

PhysicsBody3D fallingBody = world.CreateBody(new PhysicsBody3DDesc
{
    Type = PhysicsBodyType3D.Dynamic,
    Transform = new Transform3D(new Vec3(0.0f, 5.0f, 0.0f), Quat.Identity, Vec3.One),
    EnableContactEvents = true,
    EnableHitEvents = true
});

fallingBody.AddBox(new BoxShape3DDesc
{
    HalfExtents = new Vec3(0.5f, 0.5f, 0.5f),
    Density = 1.0f,
    Material = PhysicsMaterial3D.Default
});

float startY = fallingBody.Transform.Position.y;
int movedEvents = 0;
int contactBeginEvents = 0;
int contactHitEvents = 0;
for (int i = 0; i < 120; i++)
{
    world.FixedStep();
    Physics3DEvents events = world.ConsumeEvents();
    movedEvents += events.BodyMoved.Count;
    contactBeginEvents += events.ContactBegin.Count;
    contactHitEvents += events.ContactHit.Count;
}

float finalY = fallingBody.Transform.Position.y;

Console.WriteLine($"startY={startY:0.###}");
Console.WriteLine($"finalY={finalY:0.###}");
Console.WriteLine($"bodyMovedEvents={movedEvents}");
Console.WriteLine($"contactBeginEvents={contactBeginEvents}");
Console.WriteLine($"contactHitEvents={contactHitEvents}");

if (finalY >= startY)
{
    Console.Error.WriteLine("Box3D smoke failed: dynamic body did not move downward.");
    return 1;
}

if (contactBeginEvents == 0)
{
    Console.Error.WriteLine("Box3D smoke failed: contact begin events were not delivered.");
    return 1;
}

if (!RunSensorEventSmoke())
    return 1;

if (!RunPhysicsFilterSmoke())
    return 1;

if (!RunPhysicsMeshSmoke())
    return 1;

if (!RunPhysicsHeightFieldSmoke())
    return 1;

if (!RunPhysicsJointSmoke())
    return 1;

using Engine physicsEngine = Engine.CreateBuilder()
    .AddModule(new Physics3DModule())
    .AddGame(new DefaultPhysics3DSmokeGame())
    .Build();

int physicsExitCode = physicsEngine.Run(new EngineRunOptions
{
    RunUntilStopRequested = false,
    MaxFrames = 20,
    TargetFramesPerSecond = 60
});

if (physicsExitCode != 0)
    return physicsExitCode;

using Engine engine = Engine.CreateBuilder()
    .AddModule(new Collision3DModule())
    .AddGame(new Collision3DSmokeGame())
    .Build();

int collisionExitCode = engine.Run(new EngineRunOptions
{
    RunUntilStopRequested = false,
    MaxFrames = 1,
    TargetFramesPerSecond = 0
});

if (collisionExitCode != 0)
    return collisionExitCode;

return 0;

static bool RunSensorEventSmoke()
{
    PhysicsWorld3DConfig config = PhysicsWorld3DConfig.Default with
    {
        Gravity = Vec3.Zero
    };

    using PhysicsWorld3D sensorWorld = Physics3D.CreateWorld(config);
    PhysicsBody3D sensorBody = sensorWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Static,
        Transform = new Transform3D(Vec3.Zero, Quat.Identity, Vec3.One),
        IsSensor = true
    });

    sensorBody.AddSphere(new SphereShape3DDesc
    {
        Radius = 1.0f,
        Material = PhysicsMaterial3D.Default
    });

    PhysicsBody3D visitorBody = sensorWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Dynamic,
        Transform = new Transform3D(new Vec3(4.0f, 0.0f, 0.0f), Quat.Identity, Vec3.One),
        EnableSensorEvents = true
    });

    visitorBody.AddSphere(new SphereShape3DDesc
    {
        Radius = 0.25f,
        Material = PhysicsMaterial3D.Default,
        Density = 1.0f
    });

    sensorWorld.FixedStep();
    _ = sensorWorld.ConsumeEvents();
    visitorBody.Transform = new Transform3D(Vec3.Zero, Quat.Identity, Vec3.One);

    int sensorBeginEvents = 0;
    for (int i = 0; i < 5; i++)
    {
        sensorWorld.FixedStep();
        sensorBeginEvents += sensorWorld.ConsumeEvents().SensorBegin.Count;
    }

    Console.WriteLine($"sensorBeginEvents={sensorBeginEvents}");
    if (sensorBeginEvents == 0)
    {
        Console.Error.WriteLine("Box3D smoke failed: sensor begin events were not delivered.");
        return false;
    }

    return true;
}

static bool RunPhysicsFilterSmoke()
{
    using PhysicsWorld3D filterWorld = Physics3D.CreateWorld(PhysicsWorld3DConfig.Default);
    PhysicsBody3D floor = filterWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Static,
        Transform = new Transform3D(Vec3.Zero, Quat.Identity, Vec3.One),
        EnableContactEvents = true
    });

    floor.AddBox(new BoxShape3DDesc
    {
        HalfExtents = new Vec3(10.0f, 0.5f, 10.0f),
        Material = PhysicsMaterial3D.Default,
        Filter = new PhysicsCollisionFilter3D
        {
            Layer = CollisionLayer.layer1,
            CollidesWith = 1 << (int)CollisionLayer.layer1
        }
    });

    PhysicsBody3D fallingBody = filterWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Dynamic,
        Transform = new Transform3D(new Vec3(0.0f, 2.0f, 0.0f), Quat.Identity, Vec3.One),
        EnableContactEvents = true
    });

    fallingBody.AddBox(new BoxShape3DDesc
    {
        HalfExtents = new Vec3(0.5f, 0.5f, 0.5f),
        Density = 1.0f,
        Material = PhysicsMaterial3D.Default,
        Filter = new PhysicsCollisionFilter3D
        {
            Layer = CollisionLayer.layer2,
            CollidesWith = 1 << (int)CollisionLayer.layer2
        }
    });

    int contactBeginEvents = 0;
    for (int i = 0; i < 90; i++)
    {
        filterWorld.FixedStep();
        contactBeginEvents += filterWorld.ConsumeEvents().ContactBegin.Count;
    }

    float filteredY = fallingBody.Transform.Position.y;
    Console.WriteLine($"filteredY={filteredY:0.###}");
    Console.WriteLine($"filteredContactBeginEvents={contactBeginEvents}");
    if (contactBeginEvents != 0 || filteredY > -1.0f)
    {
        Console.Error.WriteLine("Box3D smoke failed: physics layer filters did not prevent collision.");
        return false;
    }

    return true;
}

static bool RunPhysicsMeshSmoke()
{
    using PhysicsWorld3D meshWorld = Physics3D.CreateWorld(PhysicsWorld3DConfig.Default);
    using PhysicsMesh3D floorMesh = Physics3D.CreateMesh(new PhysicsMesh3DDesc
    {
        Vertices =
        [
            new Vec3(-4.0f, 0.0f, -4.0f),
            new Vec3(4.0f, 0.0f, -4.0f),
            new Vec3(4.0f, 0.0f, 4.0f),
            new Vec3(-4.0f, 0.0f, 4.0f)
        ],
        Indices = [0, 2, 1, 0, 3, 2],
        IdentifyEdges = true,
        WeldVertices = true
    });

    PhysicsBody3D floor = meshWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Static,
        Transform = new Transform3D(Vec3.Zero, Quat.Identity, Vec3.One),
        EnableContactEvents = true
    });

    floor.AddMesh(new MeshShape3DDesc
    {
        Mesh = floorMesh,
        Scale = Vec3.One,
        Material = PhysicsMaterial3D.Default
    });

    PhysicsBody3D fallingBody = meshWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Dynamic,
        Transform = new Transform3D(new Vec3(0.0f, 3.0f, 0.0f), Quat.Identity, Vec3.One),
        EnableContactEvents = true
    });

    fallingBody.AddBox(new BoxShape3DDesc
    {
        HalfExtents = new Vec3(0.5f, 0.5f, 0.5f),
        Density = 1.0f,
        Material = PhysicsMaterial3D.Default
    });

    int meshContactBeginEvents = 0;
    for (int i = 0; i < 120; i++)
    {
        meshWorld.FixedStep();
        meshContactBeginEvents += meshWorld.ConsumeEvents().ContactBegin.Count;
    }

    float meshFinalY = fallingBody.Transform.Position.y;
    Console.WriteLine($"meshVertexCount={floorMesh.VertexCount}");
    Console.WriteLine($"meshTriangleCount={floorMesh.TriangleCount}");
    Console.WriteLine($"meshFinalY={meshFinalY:0.###}");
    Console.WriteLine($"meshContactBeginEvents={meshContactBeginEvents}");
    if (floorMesh.VertexCount != 4 || floorMesh.TriangleCount != 2 || meshContactBeginEvents == 0 || meshFinalY < 0.45f)
    {
        Console.Error.WriteLine("Box3D smoke failed: mesh shape did not behave as static level collision.");
        return false;
    }

    return true;
}

static bool RunPhysicsHeightFieldSmoke()
{
    using PhysicsWorld3D heightWorld = Physics3D.CreateWorld(PhysicsWorld3DConfig.Default);
    using PhysicsHeightField3D terrain = Physics3D.CreateHeightField(new PhysicsHeightField3DDesc
    {
        CountX = 5,
        CountZ = 5,
        Scale = new Vec3(1.0f, 1.0f, 1.0f),
        Heights =
        [
            0.0f, 0.0f, 0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f, 0.0f, 0.0f
        ],
        ClockwiseWinding = false
    });

    PhysicsBody3D ground = heightWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Static,
        Transform = new Transform3D(Vec3.Zero, Quat.Identity, Vec3.One),
        EnableContactEvents = true
    });

    ground.AddHeightField(new HeightFieldShape3DDesc
    {
        HeightField = terrain,
        Material = PhysicsMaterial3D.Default
    });

    PhysicsBody3D fallingBody = heightWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Dynamic,
        Transform = new Transform3D(new Vec3(2.0f, 3.0f, 2.0f), Quat.Identity, Vec3.One),
        EnableContactEvents = true
    });

    fallingBody.AddBox(new BoxShape3DDesc
    {
        HalfExtents = new Vec3(0.5f, 0.5f, 0.5f),
        Density = 1.0f,
        Material = PhysicsMaterial3D.Default
    });

    int heightContactBeginEvents = 0;
    for (int i = 0; i < 120; i++)
    {
        heightWorld.FixedStep();
        heightContactBeginEvents += heightWorld.ConsumeEvents().ContactBegin.Count;
    }

    float heightFinalY = fallingBody.Transform.Position.y;
    Console.WriteLine($"heightFieldCountX={terrain.CountX}");
    Console.WriteLine($"heightFieldCountZ={terrain.CountZ}");
    Console.WriteLine($"heightFieldFinalY={heightFinalY:0.###}");
    Console.WriteLine($"heightFieldContactBeginEvents={heightContactBeginEvents}");
    if (terrain.CountX != 5 || terrain.CountZ != 5 || heightContactBeginEvents == 0 || heightFinalY < 0.45f)
    {
        Console.Error.WriteLine("Box3D smoke failed: heightfield shape did not behave as terrain collision.");
        return false;
    }

    return true;
}

static bool RunPhysicsJointSmoke()
{
    using PhysicsWorld3D jointWorld = Physics3D.CreateWorld(PhysicsWorld3DConfig.Default);
    jointWorld.WorkerCount = 1;
    PhysicsBody3D anchor = jointWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Static,
        Transform = new Transform3D(new Vec3(0.0f, 2.0f, 0.0f), Quat.Identity, Vec3.One)
    });

    anchor.AddSphere(new SphereShape3DDesc
    {
        Radius = 0.25f,
        Material = PhysicsMaterial3D.Default
    });

    PhysicsBody3D pendulum = jointWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Dynamic,
        Transform = new Transform3D(new Vec3(0.0f, 1.0f, 0.0f), Quat.Identity, Vec3.One)
    });

    pendulum.AddSphere(new SphereShape3DDesc
    {
        Radius = 0.25f,
        Density = 1.0f,
        Material = PhysicsMaterial3D.Default
    });

    using PhysicsJoint3D distance = jointWorld.CreateDistanceJoint(new DistanceJoint3DDesc
    {
        Base = new PhysicsJoint3DBaseDesc
        {
            BodyA = anchor,
            BodyB = pendulum,
            LocalFrameA = Transform3D.Identity,
            LocalFrameB = Transform3D.Identity
        },
        Length = 1.0f,
        EnableLimit = true,
        MinLength = 0.5f,
        MaxLength = 1.5f
    });

    PhysicsBody3D parallelBody = CreateDynamicJointBody(jointWorld, new Vec3(-1.5f, 1.0f, 0.0f));
    using PhysicsJoint3D parallel = jointWorld.CreateParallelJoint(new ParallelJoint3DDesc
    {
        Base = JointBase(anchor, parallelBody),
        Hertz = 4.0f,
        DampingRatio = 1.0f,
        MaxTorque = 10.0f
    });

    PhysicsBody3D filterBody = CreateDynamicJointBody(jointWorld, new Vec3(-2.0f, 1.0f, 0.0f));
    using PhysicsJoint3D filter = jointWorld.CreateFilterJoint(new FilterJoint3DDesc
    {
        Base = JointBase(anchor, filterBody)
    });

    PhysicsBody3D motorBody = CreateDynamicJointBody(jointWorld, new Vec3(-2.5f, 1.0f, 0.0f));
    using PhysicsJoint3D motor = jointWorld.CreateMotorJoint(new MotorJoint3DDesc
    {
        Base = JointBase(anchor, motorBody),
        LinearVelocity = new Vec3(0.1f, 0.0f, 0.0f),
        MaxVelocityForce = 10.0f,
        AngularVelocity = new Vec3(0.0f, 0.0f, 0.1f),
        MaxVelocityTorque = 10.0f,
        LinearHertz = 2.0f,
        LinearDampingRatio = 1.0f,
        MaxSpringForce = 10.0f,
        AngularHertz = 2.0f,
        AngularDampingRatio = 1.0f,
        MaxSpringTorque = 10.0f
    });

    PhysicsBody3D prismaticBody = CreateDynamicJointBody(jointWorld, new Vec3(-3.0f, 1.0f, 0.0f));
    using PhysicsJoint3D prismatic = jointWorld.CreatePrismaticJoint(new PrismaticJoint3DDesc
    {
        Base = JointBase(anchor, prismaticBody),
        EnableLimit = true,
        LowerTranslation = -0.5f,
        UpperTranslation = 0.5f,
        EnableMotor = true,
        MaxMotorForce = 5.0f,
        MotorSpeed = 0.1f
    });

    PhysicsBody3D revoluteBody = CreateDynamicJointBody(jointWorld, new Vec3(-3.5f, 1.0f, 0.0f));
    using PhysicsJoint3D revolute = jointWorld.CreateRevoluteJoint(new RevoluteJoint3DDesc
    {
        Base = JointBase(anchor, revoluteBody),
        EnableLimit = true,
        LowerAngle = -0.25f,
        UpperAngle = 0.25f,
        EnableMotor = true,
        MaxMotorTorque = 5.0f,
        MotorSpeed = 0.1f
    });

    PhysicsBody3D sphericalBody = CreateDynamicJointBody(jointWorld, new Vec3(-4.0f, 1.0f, 0.0f));
    using PhysicsJoint3D spherical = jointWorld.CreateSphericalJoint(new SphericalJoint3DDesc
    {
        Base = JointBase(anchor, sphericalBody),
        EnableConeLimit = true,
        ConeAngle = 0.5f,
        EnableTwistLimit = true,
        LowerTwistAngle = -0.25f,
        UpperTwistAngle = 0.25f,
        EnableMotor = true,
        MaxMotorTorque = 5.0f,
        MotorVelocity = new Vec3(0.0f, 0.1f, 0.0f)
    });

    PhysicsBody3D wheelBody = CreateDynamicJointBody(jointWorld, new Vec3(-4.5f, 1.0f, 0.0f));
    using PhysicsJoint3D wheel = jointWorld.CreateWheelJoint(new WheelJoint3DDesc
    {
        Base = JointBase(anchor, wheelBody),
        EnableSuspensionSpring = true,
        SuspensionHertz = 4.0f,
        SuspensionDampingRatio = 1.0f,
        EnableSuspensionLimit = true,
        LowerSuspensionLimit = -0.5f,
        UpperSuspensionLimit = 0.5f,
        EnableSpinMotor = true,
        MaxSpinTorque = 5.0f,
        SpinSpeed = 1.0f,
        EnableSteering = true,
        SteeringHertz = 4.0f,
        SteeringDampingRatio = 1.0f,
        MaxSteeringTorque = 5.0f,
        EnableSteeringLimit = true,
        LowerSteeringLimit = -0.25f,
        UpperSteeringLimit = 0.25f
    });

    PhysicsBody3D welded = jointWorld.CreateBody(new PhysicsBody3DDesc
    {
        Type = PhysicsBodyType3D.Dynamic,
        Transform = new Transform3D(new Vec3(1.0f, 1.0f, 0.0f), Quat.Identity, Vec3.One)
    });

    welded.AddBox(new BoxShape3DDesc
    {
        HalfExtents = new Vec3(0.2f, 0.2f, 0.2f),
        Density = 1.0f,
        Material = PhysicsMaterial3D.Default
    });

    using PhysicsJoint3D weld = jointWorld.CreateWeldJoint(new WeldJoint3DDesc
    {
        Base = new PhysicsJoint3DBaseDesc
        {
            BodyA = pendulum,
            BodyB = welded,
            LocalFrameA = Transform3D.Identity,
            LocalFrameB = Transform3D.Identity
        },
        LinearDampingRatio = 1.0f,
        AngularDampingRatio = 1.0f
    });

    using PhysicsRecording3D recording = Physics3D.CreateRecording(1024 * 1024);
    jointWorld.StartRecording(recording);
    for (int i = 0; i < 10; i++)
        jointWorld.FixedStep();
    jointWorld.StopRecording();

    int debugSegments = 0;
    int debugSpheres = 0;
    jointWorld.DebugDraw(new PhysicsDebugDraw3DCallbacks
    {
        DrawSegment = (_, _, _) => debugSegments++,
        DrawSphere = (_, _, _, _) => debugSpheres++
    }, PhysicsDebugDraw3DOptions.Default with
    {
        DrawJoints = true,
        DrawShapes = true
    });

    Vec3 distanceForce = distance.ConstraintForce;
    Vec3 weldTorque = weld.ConstraintTorque;
    Console.WriteLine($"largeWorldDoublePrecision={Physics3D.IsDoublePrecision}");
    Console.WriteLine($"workerCount={jointWorld.WorkerCount}");
    Console.WriteLine($"parallelJointType={parallel.Type}");
    Console.WriteLine($"distanceJointType={distance.Type}");
    Console.WriteLine($"filterJointType={filter.Type}");
    Console.WriteLine($"motorJointType={motor.Type}");
    Console.WriteLine($"prismaticJointType={prismatic.Type}");
    Console.WriteLine($"revoluteJointType={revolute.Type}");
    Console.WriteLine($"sphericalJointType={spherical.Type}");
    Console.WriteLine($"weldJointType={weld.Type}");
    Console.WriteLine($"wheelJointType={wheel.Type}");
    Console.WriteLine($"distanceJointForce={distanceForce.Length:0.###}");
    Console.WriteLine($"weldJointTorque={weldTorque.Length:0.###}");
    Console.WriteLine($"debugDrawSegments={debugSegments}");
    Console.WriteLine($"debugDrawSpheres={debugSpheres}");
    Console.WriteLine($"recordingSize={recording.Size}");
    if (parallel.Type != PhysicsJoint3DType.Parallel ||
        distance.Type != PhysicsJoint3DType.Distance ||
        filter.Type != PhysicsJoint3DType.Filter ||
        motor.Type != PhysicsJoint3DType.Motor ||
        prismatic.Type != PhysicsJoint3DType.Prismatic ||
        revolute.Type != PhysicsJoint3DType.Revolute ||
        spherical.Type != PhysicsJoint3DType.Spherical ||
        weld.Type != PhysicsJoint3DType.Weld ||
        wheel.Type != PhysicsJoint3DType.Wheel ||
        jointWorld.WorkerCount != 1 ||
        debugSegments == 0 ||
        recording.Size == 0)
    {
        Console.Error.WriteLine("Box3D smoke failed: joint/debug-draw/worker APIs were not preserved.");
        return false;
    }

    return true;

    static PhysicsBody3D CreateDynamicJointBody(PhysicsWorld3D world, Vec3 position)
    {
        PhysicsBody3D body = world.CreateBody(new PhysicsBody3DDesc
        {
            Type = PhysicsBodyType3D.Dynamic,
            Transform = new Transform3D(position, Quat.Identity, Vec3.One)
        });

        body.AddSphere(new SphereShape3DDesc
        {
            Radius = 0.2f,
            Density = 1.0f,
            Material = PhysicsMaterial3D.Default
        });

        return body;
    }

    static PhysicsJoint3DBaseDesc JointBase(PhysicsBody3D bodyA, PhysicsBody3D bodyB)
    {
        return new PhysicsJoint3DBaseDesc
        {
            BodyA = bodyA,
            BodyB = bodyB,
            LocalFrameA = Transform3D.Identity,
            LocalFrameB = Transform3D.Identity
        };
    }
}

internal sealed class DefaultPhysics3DSmokeGame : FoxGame
{
    private Transform3D boundTransform = new(new Vec3(0.0f, 3.0f, 0.0f), Quat.Identity, Vec3.One);
    private float startY;

    public override void OnFirstUpdate()
    {
        PhysicsWorld3D world = Physics3D.DefaultWorld;
        PhysicsBody3D floor = world.CreateBody(new PhysicsBody3DDesc
        {
            Type = PhysicsBodyType3D.Static,
            Transform = new Transform3D(Vec3.Zero, Quat.Identity, Vec3.One),
            EnableContactEvents = true
        });

        floor.AddBox(new BoxShape3DDesc
        {
            HalfExtents = new Vec3(10.0f, 0.5f, 10.0f),
            Material = PhysicsMaterial3D.Default
        });

        PhysicsBody3D body = world.CreateBody(new PhysicsBody3DDesc
        {
            Type = PhysicsBodyType3D.Dynamic,
            Transform = boundTransform,
            EnableContactEvents = true
        });

        body.AddBox(new BoxShape3DDesc
        {
            HalfExtents = new Vec3(0.5f, 0.5f, 0.5f),
            Density = 1.0f,
            Material = PhysicsMaterial3D.Default
        });

        _ = Physics3D.BindBodyToTransform(body, value => boundTransform = value);
        startY = boundTransform.Position.y;
    }

    public override void OnUpdate()
    {
        if (Context.Clock.Time.FrameIndex < 12)
            return;

        Physics3DEvents events = Physics3D.ConsumeEvents();
        Console.WriteLine($"defaultWorldBoundY={boundTransform.Position.y:0.###}");
        Console.WriteLine($"defaultWorldMovedEvents={events.BodyMoved.Count}");
        if (boundTransform.Position.y >= startY || events.BodyMoved.Count == 0)
            throw new InvalidOperationException("Box3D smoke failed: default Physics3D world did not step and sync transforms.");

        Context.RequestStop();
    }
}

internal sealed class Collision3DSmokeGame : FoxGame
{
    public override void OnFirstUpdate()
    {
        Collider3D box = Collision3D.AddBox(new Vec3(0.0f, 0.0f, 0.0f), new Vec3(2.0f, 2.0f, 2.0f), CollisionLayer.layer1);
        Collider3D sphere = Collision3D.AddSphere(new Vec3(0.75f, 0.0f, 0.0f), 0.5f, CollisionLayer.layer2);
        Collider3D far = Collision3D.AddSphere(new Vec3(8.0f, 0.0f, 0.0f), 0.5f, CollisionLayer.layer3);

        RaycastHit3D hit = Collision3D.Raycast(new Vec3(-4.0f, 0.0f, 0.0f), new Vec3(4.0f, 0.0f, 0.0f), (int)CollisionLayer.layer1);
        if (!hit.hit || !ReferenceEquals(hit.collider, box))
            throw new InvalidOperationException("Collision3D smoke failed: raycast did not hit the layer1 box.");

        RaycastHit3D[] allHits = Collision3D.RaycastAll(new Vec3(-4.0f, 0.0f, 0.0f), new Vec3(4.0f, 0.0f, 0.0f));
        if (allHits.Length < 2)
            throw new InvalidOperationException("Collision3D smoke failed: RaycastAll did not return multiple Box3D hits.");

        IReadOnlyList<Collider3D> overlaps = Collision3D.OverlapCollider(box);
        if (!overlaps.Contains(sphere) || overlaps.Contains(far))
            throw new InvalidOperationException("Collision3D smoke failed: overlap query returned unexpected results.");

        Collision3D.SetLayersCollide(CollisionLayer.layer1, CollisionLayer.layer2, false);
        if (Collision3D.OverlapCollider(box).Contains(sphere))
            throw new InvalidOperationException("Collision3D smoke failed: layer filter did not remove overlap.");

        Collision3D.SetLayersCollide(CollisionLayer.layer1, CollisionLayer.layer2, true);
        sphere.SetPosition(new Vec3(4.0f, 0.0f, 0.0f));
        if (Collision3D.OverlapCollider(box).Contains(sphere))
            throw new InvalidOperationException("Collision3D smoke failed: persistent transform sync did not move the sphere.");

        sphere.SetSphere(new Vec3(1.2f, 0.0f, 0.0f), 0.1f);
        if (Collision3D.OverlapCollider(box).Contains(sphere))
            throw new InvalidOperationException("Collision3D smoke failed: persistent geometry sync did not shrink the sphere.");

        sphere.SetSphere(new Vec3(1.2f, 0.0f, 0.0f), 0.5f);
        if (!Collision3D.OverlapCollider(box).Contains(sphere))
            throw new InvalidOperationException("Collision3D smoke failed: persistent geometry sync did not expand the sphere.");

        Console.WriteLine($"collisionRayHit={hit.hit}");
        Console.WriteLine($"collisionRayAllHits={allHits.Length}");
        Console.WriteLine($"collisionOverlapHits={overlaps.Count}");
        Console.WriteLine("collisionPersistentSync=True");
        Context.RequestStop();
    }
}
