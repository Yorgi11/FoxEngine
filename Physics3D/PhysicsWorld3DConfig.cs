namespace FoxEngine.Physics3D;

public readonly struct PhysicsWorld3DConfig
{
    public Vec3 Gravity { get; init; }
    public float FixedDeltaTime { get; init; }
    public int SubSteps { get; init; }
    public bool EnableSleep { get; init; }
    public int WorkerCount { get; init; }

    public static PhysicsWorld3DConfig Default => new()
    {
        Gravity = new Vec3(0.0f, -9.81f, 0.0f),
        FixedDeltaTime = 1.0f / 60.0f,
        SubSteps = 4,
        EnableSleep = true,
        WorkerCount = 1
    };

    internal PhysicsWorld3DConfig Normalize()
    {
        return new PhysicsWorld3DConfig
        {
            Gravity = Gravity,
            FixedDeltaTime = FixedDeltaTime > 0.0f ? FixedDeltaTime : 1.0f / 60.0f,
            SubSteps = SubSteps > 0 ? SubSteps : 4,
            EnableSleep = EnableSleep,
            WorkerCount = WorkerCount > 0 ? WorkerCount : 1
        };
    }
}
