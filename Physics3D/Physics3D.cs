using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Modules;
using FoxEngine.Contracts.Physics3D;
using FoxEngine.Contracts.Runtime;
using FoxEngine.Physics3D.Box3D;

namespace FoxEngine.Physics3D;

public static class Physics3D
{
    private static IPhysics3D? current;

    internal static void Bind(IPhysics3D physics)
    {
        current = physics;
    }

    internal static void Unbind(IPhysics3D physics)
    {
        if (ReferenceEquals(current, physics))
            current = null;
    }

    public static PhysicsWorld3D DefaultWorld => Required.DefaultWorld;

    public static bool IsDoublePrecision => Required.IsDoublePrecision;

    public static PhysicsWorld3D CreateWorld(PhysicsWorld3DConfig config)
    {
        return Required.CreateWorld(config);
    }

    public static PhysicsRecording3D CreateRecording(int byteCapacity)
    {
        return Required.CreateRecording(byteCapacity);
    }

    public static PhysicsRecording3D LoadRecording(string path)
    {
        return Required.LoadRecording(path);
    }

    public static PhysicsMesh3D CreateMesh(PhysicsMesh3DDesc desc)
    {
        return Required.CreateMesh(desc);
    }

    public static PhysicsHeightField3D CreateHeightField(PhysicsHeightField3DDesc desc)
    {
        return Required.CreateHeightField(desc);
    }

    public static Physics3DEvents ConsumeEvents()
    {
        return Required.ConsumeEvents();
    }

    public static Physics3DTransformBinding BindBodyToTransform(PhysicsBody3D body, Action<Transform3D> writeTransform)
    {
        return Required.BindBodyToTransform(body, writeTransform);
    }

    public static Physics3DTransformBinding BindTransformToBody(PhysicsBody3D body, Func<Transform3D> readTransform)
    {
        return Required.BindTransformToBody(body, readTransform);
    }

    public static Physics3DTransformBinding BindTransform(
        PhysicsBody3D body,
        Func<Transform3D> readTransform,
        Action<Transform3D> writeTransform,
        Physics3DTransformSyncMode syncMode)
    {
        return Required.BindTransform(body, readTransform, writeTransform, syncMode);
    }

    private static IPhysics3D Required => current ??= new Box3DPhysicsBackend();
}

public sealed class Physics3DModule : EngineModuleBase, IUpdateSystem
{
    private readonly IPhysics3D physics;

    public Physics3DModule()
        : this(new Box3DPhysicsBackend())
    {
    }

    public Physics3DModule(IPhysics3D physics)
    {
        this.physics = physics ?? throw new ArgumentNullException(nameof(physics));
    }

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.physics3D"),
        Name = "FoxEngine Physics3D",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Physics3D,
                ContractType = typeof(IPhysics3D),
                Name = "Physics3D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IPhysics3D>(Capabilities.Physics3D, physics);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        FoxEngine.Physics3D.Physics3D.Bind(physics);
        return ValueTask.CompletedTask;
    }

    public void Update(in EngineTime time)
    {
        if (physics is IPhysics3DUpdateDriver updateDriver)
            updateDriver.UpdateDefaultWorld(time);
    }

    public override ValueTask DisposeAsync()
    {
        if (physics is IDisposable disposable)
            disposable.Dispose();

        FoxEngine.Physics3D.Physics3D.Unbind(physics);
        return ValueTask.CompletedTask;
    }
}
