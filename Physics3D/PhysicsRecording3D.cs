namespace FoxEngine.Physics3D;

public sealed class PhysicsRecording3D : IDisposable
{
    private readonly IPhysicsRecording3DBackend backend;
    private bool disposed;

    internal PhysicsRecording3D(IPhysicsRecording3DBackend backend)
    {
        this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
    }

    internal IPhysicsRecording3DBackend Backend => backend;

    public int Size
    {
        get
        {
            ThrowIfDisposed();
            return backend.Size;
        }
    }

    public byte[] ToArray()
    {
        ThrowIfDisposed();
        return backend.ToArray();
    }

    public bool Save(string path)
    {
        ThrowIfDisposed();
        return backend.Save(path);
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
