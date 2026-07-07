namespace FoxEngine.Physics3D;

public sealed class PhysicsShape3D : IDisposable
{
    private readonly IPhysicsShape3DBackend backend;
    private bool disposed;

    internal PhysicsShape3D(IPhysicsShape3DBackend backend)
    {
        this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
    }

    internal IPhysicsShape3DBackend Backend => backend;

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        backend.Dispose();
    }
}
