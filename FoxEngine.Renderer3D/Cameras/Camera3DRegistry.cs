using System.Diagnostics.CodeAnalysis;

namespace FoxEngine.Renderer3D;

internal sealed class Camera3DRegistry
{
    private readonly Dictionary<Camera3DHandle, Camera3D> cameras = new();
    private uint next = 1;

    public Camera3DHandle CreatePerspective(
        Vec3 position,
        Quat rotation,
        float verticalFovDegrees,
        float aspectRatio,
        float nearPlane,
        float farPlane)
    {
        Camera3DHandle handle = new(next++);
        cameras[handle] = new Camera3D
        {
            Handle = handle,
            Transform = new Transform3D(position, rotation, Vec3.One),
            VerticalFovDegrees = verticalFovDegrees,
            AspectRatio = aspectRatio,
            NearPlane = nearPlane,
            FarPlane = farPlane
        };
        return handle;
    }

    public bool TryGet(Camera3DHandle handle, [NotNullWhen(true)] out Camera3D? camera) => cameras.TryGetValue(handle, out camera);
}
