namespace FoxEngine.Renderer3D;

internal sealed class Camera3D
{
    public required Camera3DHandle Handle { get; init; }
    public Transform3D Transform { get; set; }
    public float VerticalFovDegrees { get; set; }
    public float AspectRatio { get; set; }
    public float NearPlane { get; set; }
    public float FarPlane { get; set; }

    public Vec3 Forward => Transform.Forward;
    public Vec3 Right => Transform.Right;
    public Vec3 Up => Transform.Up;
}
