namespace FoxEngine.Physics3D;

public sealed class PhysicsWorld3D : IDisposable
{
    private readonly IPhysicsWorld3DBackend backend;
    private bool disposed;

    internal PhysicsWorld3D(PhysicsWorld3DConfig config, IPhysicsWorld3DBackend backend)
    {
        Config = config.Normalize();
        this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
    }

    public PhysicsWorld3DConfig Config { get; }

    public int WorkerCount
    {
        get
        {
            ThrowIfDisposed();
            return backend.WorkerCount;
        }
        set
        {
            ThrowIfDisposed();
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Physics worker count must be at least one.");

            backend.WorkerCount = value;
        }
    }

    public PhysicsBody3D CreateBody(PhysicsBody3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateBody(this, desc);
    }

    public void DestroyBody(PhysicsBody3D body)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(body);
        backend.DestroyBody(body);
    }

    public PhysicsJoint3D CreateParallelJoint(ParallelJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateParallelJoint(this, desc);
    }

    public PhysicsJoint3D CreateDistanceJoint(DistanceJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateDistanceJoint(this, desc);
    }

    public PhysicsJoint3D CreateFilterJoint(FilterJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateFilterJoint(this, desc);
    }

    public PhysicsJoint3D CreateMotorJoint(MotorJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateMotorJoint(this, desc);
    }

    public PhysicsJoint3D CreatePrismaticJoint(PrismaticJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreatePrismaticJoint(this, desc);
    }

    public PhysicsJoint3D CreateRevoluteJoint(RevoluteJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateRevoluteJoint(this, desc);
    }

    public PhysicsJoint3D CreateSphericalJoint(SphericalJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateSphericalJoint(this, desc);
    }

    public PhysicsJoint3D CreateWeldJoint(WeldJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateWeldJoint(this, desc);
    }

    public PhysicsJoint3D CreateWheelJoint(WheelJoint3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.CreateWheelJoint(this, desc);
    }

    public void DebugDraw(in PhysicsDebugDraw3DCallbacks callbacks, in PhysicsDebugDraw3DOptions options = default)
    {
        ThrowIfDisposed();
        backend.DebugDraw(in callbacks, in options);
    }

    public void StartRecording(PhysicsRecording3D recording)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(recording);
        backend.StartRecording(recording);
    }

    public void StopRecording()
    {
        ThrowIfDisposed();
        backend.StopRecording();
    }

    public void Step(float deltaTime)
    {
        ThrowIfDisposed();
        if (deltaTime <= 0.0f)
            throw new ArgumentOutOfRangeException(nameof(deltaTime), "Physics step delta time must be greater than zero.");

        backend.Step(deltaTime, Config.SubSteps);
    }

    public void FixedStep()
    {
        ThrowIfDisposed();
        backend.Step(Config.FixedDeltaTime, Config.SubSteps);
    }

    public Physics3DEvents ConsumeEvents()
    {
        ThrowIfDisposed();
        return backend.ConsumeEvents();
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
