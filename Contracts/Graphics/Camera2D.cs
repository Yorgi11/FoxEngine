using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public sealed class Camera2D
{
    private static Camera2D? main;

    public Camera2DHandle Handle { get; internal set; }
    public Vec2 Position { get; set; }
    public float RotationRadians { get; set; }
    public float Zoom { get; set; } = 1.0f;
    public Vec2 ViewSize { get; set; }

    public static Camera2D Main
    {
        get => main ??= CreateMain();
        set => main = value ?? throw new ArgumentNullException(nameof(value));
    }

    public static Camera2D Create(Vec2 position, Vec2 viewSize, float zoom = 1.0f)
    {
        return new Camera2D
        {
            Position = position,
            ViewSize = viewSize,
            Zoom = zoom
        };
    }

    public static Camera2D CreateMain(Vec2? viewSize = null)
    {
        Camera2D camera = Create(Vec2.Zero, viewSize ?? Vec2.Zero);
        main = camera;
        return camera;
    }
}
