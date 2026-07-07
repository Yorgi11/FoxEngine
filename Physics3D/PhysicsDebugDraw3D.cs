namespace FoxEngine.Physics3D;

public readonly struct PhysicsDebugDraw3DOptions
{
    public bool DrawShapes { get; init; }
    public bool DrawJoints { get; init; }
    public bool DrawJointExtras { get; init; }
    public bool DrawBounds { get; init; }
    public bool DrawMass { get; init; }
    public bool DrawBodyNames { get; init; }
    public bool DrawContacts { get; init; }
    public int DrawAnchorA { get; init; }
    public bool DrawGraphColors { get; init; }
    public bool DrawContactFeatures { get; init; }
    public bool DrawContactNormals { get; init; }
    public bool DrawContactForces { get; init; }
    public bool DrawFrictionForces { get; init; }
    public bool DrawIslands { get; init; }
    public float ForceScale { get; init; }
    public float JointScale { get; init; }
    public Vec3 BoundsMin { get; init; }
    public Vec3 BoundsMax { get; init; }

    public static PhysicsDebugDraw3DOptions Default => new()
    {
        DrawShapes = true,
        DrawJoints = true,
        DrawBounds = false,
        DrawContacts = true,
        ForceScale = 1.0f,
        JointScale = 1.0f,
        BoundsMin = new Vec3(-1000.0f, -1000.0f, -1000.0f),
        BoundsMax = new Vec3(1000.0f, 1000.0f, 1000.0f)
    };

    internal PhysicsDebugDraw3DOptions Normalize()
    {
        PhysicsDebugDraw3DOptions defaults = Default;
        bool useDefaultBounds = BoundsMin.LengthSquared == 0.0f && BoundsMax.LengthSquared == 0.0f;
        return new PhysicsDebugDraw3DOptions
        {
            DrawShapes = DrawShapes,
            DrawJoints = DrawJoints,
            DrawJointExtras = DrawJointExtras,
            DrawBounds = DrawBounds,
            DrawMass = DrawMass,
            DrawBodyNames = DrawBodyNames,
            DrawContacts = DrawContacts,
            DrawAnchorA = DrawAnchorA,
            DrawGraphColors = DrawGraphColors,
            DrawContactFeatures = DrawContactFeatures,
            DrawContactNormals = DrawContactNormals,
            DrawContactForces = DrawContactForces,
            DrawFrictionForces = DrawFrictionForces,
            DrawIslands = DrawIslands,
            ForceScale = ForceScale > 0.0f ? ForceScale : defaults.ForceScale,
            JointScale = JointScale > 0.0f ? JointScale : defaults.JointScale,
            BoundsMin = useDefaultBounds ? defaults.BoundsMin : BoundsMin,
            BoundsMax = useDefaultBounds ? defaults.BoundsMax : BoundsMax
        };
    }
}

public readonly struct PhysicsDebugDraw3DCallbacks
{
    public Func<IntPtr, Transform3D, uint, bool>? DrawShape { get; init; }
    public Action<Vec3, Vec3, uint>? DrawSegment { get; init; }
    public Action<Transform3D>? DrawTransform { get; init; }
    public Action<Vec3, float, uint>? DrawPoint { get; init; }
    public Action<Vec3, float, uint, float>? DrawSphere { get; init; }
    public Action<Vec3, Vec3, float, uint, float>? DrawCapsule { get; init; }
    public Action<Vec3, Vec3, uint>? DrawBounds { get; init; }
    public Action<Vec3, Transform3D, uint>? DrawBox { get; init; }
    public Action<Vec3, string, uint>? DrawString { get; init; }
}
