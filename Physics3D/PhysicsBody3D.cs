namespace FoxEngine.Physics3D;

public sealed class PhysicsBody3D : IDisposable
{
    private readonly IPhysicsBody3DBackend backend;
    private bool disposed;

    internal PhysicsBody3D(PhysicsBodyType3D type, IPhysicsBody3DBackend backend)
    {
        Type = type;
        this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
    }

    internal IPhysicsBody3DBackend Backend => backend;

    public PhysicsBodyType3D Type { get; }

    public Transform3D Transform
    {
        get
        {
            ThrowIfDisposed();
            return backend.Transform;
        }
        set
        {
            ThrowIfDisposed();
            backend.Transform = value;
        }
    }

    public Vec3 LinearVelocity
    {
        get
        {
            ThrowIfDisposed();
            return backend.LinearVelocity;
        }
        set
        {
            ThrowIfDisposed();
            backend.LinearVelocity = value;
        }
    }

    public Vec3 AngularVelocity
    {
        get
        {
            ThrowIfDisposed();
            return backend.AngularVelocity;
        }
        set
        {
            ThrowIfDisposed();
            backend.AngularVelocity = value;
        }
    }

    public PhysicsShape3D AddBox(BoxShape3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.AddBox(this, desc);
    }

    public PhysicsShape3D AddSphere(SphereShape3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.AddSphere(this, desc);
    }

    public PhysicsShape3D AddCapsule(CapsuleShape3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.AddCapsule(this, desc);
    }

    public PhysicsShape3D AddMesh(MeshShape3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.AddMesh(this, desc);
    }

    public PhysicsShape3D AddHeightField(HeightFieldShape3DDesc desc)
    {
        ThrowIfDisposed();
        return backend.AddHeightField(this, desc);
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
