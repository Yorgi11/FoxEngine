namespace FoxEngine.Physics3D;

public enum Physics3DTransformSyncMode
{
    BodyToTransform,
    TransformToBody
}

public sealed class Physics3DTransformBinding : IDisposable
{
    private readonly Action<Physics3DTransformBinding> unregister;
    private bool disposed;

    internal Physics3DTransformBinding(
        PhysicsBody3D body,
        Func<Transform3D>? readTransform,
        Action<Transform3D>? writeTransform,
        Physics3DTransformSyncMode syncMode,
        Action<Physics3DTransformBinding> unregister)
    {
        Body = body ?? throw new ArgumentNullException(nameof(body));
        ReadTransform = readTransform;
        WriteTransform = writeTransform;
        SyncMode = syncMode;
        this.unregister = unregister ?? throw new ArgumentNullException(nameof(unregister));
    }

    public PhysicsBody3D Body { get; }
    public Func<Transform3D>? ReadTransform { get; }
    public Action<Transform3D>? WriteTransform { get; }
    public Physics3DTransformSyncMode SyncMode { get; }
    public bool Enabled { get; set; } = true;

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        unregister(this);
    }
}
