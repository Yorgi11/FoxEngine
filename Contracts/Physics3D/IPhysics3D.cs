using FoxEngine.Contracts.Capabilities;
using FoxEngine.Physics3D;

namespace FoxEngine.Contracts.Physics3D;

public interface IPhysics3D : IEngineCapability
{
    bool IsDoublePrecision { get; }

    PhysicsWorld3D DefaultWorld { get; }

    PhysicsWorld3D CreateWorld(PhysicsWorld3DConfig config);

    PhysicsRecording3D CreateRecording(int byteCapacity);

    PhysicsRecording3D LoadRecording(string path);

    PhysicsMesh3D CreateMesh(PhysicsMesh3DDesc desc);

    PhysicsHeightField3D CreateHeightField(PhysicsHeightField3DDesc desc);

    Physics3DEvents ConsumeEvents();

    Physics3DTransformBinding BindBodyToTransform(PhysicsBody3D body, Action<Transform3D> writeTransform);

    Physics3DTransformBinding BindTransformToBody(PhysicsBody3D body, Func<Transform3D> readTransform);

    Physics3DTransformBinding BindTransform(
        PhysicsBody3D body,
        Func<Transform3D> readTransform,
        Action<Transform3D> writeTransform,
        Physics3DTransformSyncMode syncMode);
}
