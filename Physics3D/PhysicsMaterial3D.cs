namespace FoxEngine.Physics3D;

public readonly struct PhysicsMaterial3D
{
    public float Friction { get; init; }
    public float Restitution { get; init; }
    public float Density { get; init; }

    public static PhysicsMaterial3D Default => new()
    {
        Friction = 0.6f,
        Restitution = 0.0f,
        Density = 1.0f
    };
}
