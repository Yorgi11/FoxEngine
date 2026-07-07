namespace FoxEngine.Physics3D;

internal interface IPhysicsWorld3DBackend : IDisposable
{
    PhysicsBody3D CreateBody(PhysicsWorld3D owner, PhysicsBody3DDesc desc);
    void DestroyBody(PhysicsBody3D body);
    PhysicsJoint3D CreateParallelJoint(PhysicsWorld3D owner, ParallelJoint3DDesc desc);
    PhysicsJoint3D CreateDistanceJoint(PhysicsWorld3D owner, DistanceJoint3DDesc desc);
    PhysicsJoint3D CreateFilterJoint(PhysicsWorld3D owner, FilterJoint3DDesc desc);
    PhysicsJoint3D CreateMotorJoint(PhysicsWorld3D owner, MotorJoint3DDesc desc);
    PhysicsJoint3D CreatePrismaticJoint(PhysicsWorld3D owner, PrismaticJoint3DDesc desc);
    PhysicsJoint3D CreateRevoluteJoint(PhysicsWorld3D owner, RevoluteJoint3DDesc desc);
    PhysicsJoint3D CreateSphericalJoint(PhysicsWorld3D owner, SphericalJoint3DDesc desc);
    PhysicsJoint3D CreateWeldJoint(PhysicsWorld3D owner, WeldJoint3DDesc desc);
    PhysicsJoint3D CreateWheelJoint(PhysicsWorld3D owner, WheelJoint3DDesc desc);
    int WorkerCount { get; set; }
    void DebugDraw(in PhysicsDebugDraw3DCallbacks callbacks, in PhysicsDebugDraw3DOptions options);
    void StartRecording(PhysicsRecording3D recording);
    void StopRecording();
    void Step(float deltaTime, int subSteps);
    Physics3DEvents ConsumeEvents();
}

internal interface IPhysicsBody3DBackend : IDisposable
{
    Transform3D Transform { get; set; }
    Vec3 LinearVelocity { get; set; }
    Vec3 AngularVelocity { get; set; }

    PhysicsShape3D AddBox(PhysicsBody3D owner, BoxShape3DDesc desc);
    PhysicsShape3D AddSphere(PhysicsBody3D owner, SphereShape3DDesc desc);
    PhysicsShape3D AddCapsule(PhysicsBody3D owner, CapsuleShape3DDesc desc);
    PhysicsShape3D AddMesh(PhysicsBody3D owner, MeshShape3DDesc desc);
    PhysicsShape3D AddHeightField(PhysicsBody3D owner, HeightFieldShape3DDesc desc);
}

internal interface IPhysicsShape3DBackend : IDisposable
{
}

internal interface IPhysicsMesh3DBackend : IDisposable
{
    int VertexCount { get; }
    int TriangleCount { get; }
}

internal interface IPhysicsHeightField3DBackend : IDisposable
{
    int CountX { get; }
    int CountZ { get; }
    int CellCount { get; }
}

internal interface IPhysicsJoint3DBackend : IDisposable
{
    Vec3 ConstraintForce { get; }
    Vec3 ConstraintTorque { get; }
}

internal interface IPhysicsRecording3DBackend : IDisposable
{
    int Size { get; }
    byte[] ToArray();
    bool Save(string path);
}
