using System.Runtime.InteropServices;

namespace FoxEngine.Physics3D.Box3D.Native;

// Native layouts verified against Box3D v0.1.0 headers under native/box3d/src/include/box3d.
internal enum B3BodyType
{
    Static = 0,
    Kinematic = 1,
    Dynamic = 2
}

internal enum B3JointType
{
    Parallel = 0,
    Distance = 1,
    Filter = 2,
    Motor = 3,
    Prismatic = 4,
    Revolute = 5,
    Spherical = 6,
    Weld = 7,
    Wheel = 8
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Vec3
{
    public float X;
    public float Y;
    public float Z;

    public B3Vec3(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public static B3Vec3 From(Vec3 value) => new(value.x, value.y, value.z);
    public readonly Vec3 ToVec3() => new(X, Y, Z);
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Quat
{
    public B3Vec3 V;
    public float S;

    public B3Quat(B3Vec3 v, float s)
    {
        V = v;
        S = s;
    }

    public static B3Quat From(Quat value) => new(new B3Vec3(value.x, value.y, value.z), value.w);
    public readonly Quat ToQuat() => new(V.X, V.Y, V.Z, S);
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Transform
{
    public B3Vec3 Position;
    public B3Quat Rotation;

    public B3Transform(B3Vec3 position, B3Quat rotation)
    {
        Position = position;
        Rotation = rotation;
    }

    public static B3Transform From(Transform3D value) => new(B3Vec3.From(value.Position), B3Quat.From(value.Rotation));
    public readonly Transform3D ToTransform3D() => new(Position.ToVec3(), Rotation.ToQuat(), Vec3.One);
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Capacity
{
    public int StaticShapeCount;
    public int DynamicShapeCount;
    public int StaticBodyCount;
    public int DynamicBodyCount;
    public int ContactCount;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3WorldDef
{
    public B3Vec3 Gravity;
    public float RestitutionThreshold;
    public float HitEventThreshold;
    public float ContactHertz;
    public float ContactDampingRatio;
    public float ContactSpeed;
    public float MaximumLinearSpeed;
    public IntPtr FrictionCallback;
    public IntPtr RestitutionCallback;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSleep;
    [MarshalAs(UnmanagedType.I1)] public bool EnableContinuous;
    public uint WorkerCount;
    public IntPtr EnqueueTask;
    public IntPtr FinishTask;
    public IntPtr UserTaskContext;
    public IntPtr UserData;
    public IntPtr CreateDebugShape;
    public IntPtr DestroyDebugShape;
    public IntPtr UserDebugShapeContext;
    public B3Capacity Capacity;
    public int InternalValue;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3MotionLocks
{
    [MarshalAs(UnmanagedType.I1)] public bool LinearX;
    [MarshalAs(UnmanagedType.I1)] public bool LinearY;
    [MarshalAs(UnmanagedType.I1)] public bool LinearZ;
    [MarshalAs(UnmanagedType.I1)] public bool AngularX;
    [MarshalAs(UnmanagedType.I1)] public bool AngularY;
    [MarshalAs(UnmanagedType.I1)] public bool AngularZ;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3BodyDef
{
    public B3BodyType Type;
    public B3Vec3 Position;
    public B3Quat Rotation;
    public B3Vec3 LinearVelocity;
    public B3Vec3 AngularVelocity;
    public float LinearDamping;
    public float AngularDamping;
    public float GravityScale;
    public float SleepThreshold;
    public IntPtr Name;
    public IntPtr UserData;
    public B3MotionLocks MotionLocks;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSleep;
    [MarshalAs(UnmanagedType.I1)] public bool IsAwake;
    [MarshalAs(UnmanagedType.I1)] public bool IsBullet;
    [MarshalAs(UnmanagedType.I1)] public bool IsEnabled;
    [MarshalAs(UnmanagedType.I1)] public bool AllowFastRotation;
    [MarshalAs(UnmanagedType.I1)] public bool EnableContactRecycling;
    public int InternalValue;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Filter
{
    public ulong CategoryBits;
    public ulong MaskBits;
    public int GroupIndex;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3SurfaceMaterial
{
    public float Friction;
    public float Restitution;
    public float RollingResistance;
    public B3Vec3 TangentVelocity;
    public ulong UserMaterialId;
    public uint CustomColor;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3ShapeDef
{
    public IntPtr UserData;
    public IntPtr Materials;
    public int MaterialCount;
    public B3SurfaceMaterial BaseMaterial;
    public float Density;
    public float ExplosionScale;
    public B3Filter Filter;
    [MarshalAs(UnmanagedType.I1)] public bool EnableCustomFiltering;
    [MarshalAs(UnmanagedType.I1)] public bool IsSensor;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSensorEvents;
    [MarshalAs(UnmanagedType.I1)] public bool EnableContactEvents;
    [MarshalAs(UnmanagedType.I1)] public bool EnableHitEvents;
    [MarshalAs(UnmanagedType.I1)] public bool EnablePreSolveEvents;
    [MarshalAs(UnmanagedType.I1)] public bool InvokeContactCreation;
    [MarshalAs(UnmanagedType.I1)] public bool UpdateBodyMass;
    public int InternalValue;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Sphere
{
    public B3Vec3 Center;
    public float Radius;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Capsule
{
    public B3Vec3 Center1;
    public B3Vec3 Center2;
    public float Radius;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Aabb
{
    public B3Vec3 LowerBound;
    public B3Vec3 UpperBound;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3Matrix3
{
    public B3Vec3 Cx;
    public B3Vec3 Cy;
    public B3Vec3 Cz;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3HullData
{
    public ulong Version;
    public int ByteCount;
    public uint Hash;
    public B3Aabb Aabb;
    public float SurfaceArea;
    public float Volume;
    public float InnerRadius;
    public B3Vec3 Center;
    public B3Matrix3 CentralInertia;
    public int VertexCount;
    public int VertexOffset;
    public int PointOffset;
    public int EdgeCount;
    public int EdgeOffset;
    public int FaceCount;
    public int FaceOffset;
    public int PlaneOffset;
    public int Padding;
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct B3BoxHull
{
    public B3HullData Base;
    public fixed byte BoxVertices[8];
    public fixed float BoxPoints[8 * 3];
    public fixed byte BoxEdges[24 * 4];
    public fixed byte BoxFaces[6];
    public fixed byte Padding[2];
    public fixed float BoxPlanes[6 * 4];
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3BodyMoveEvent
{
    public IntPtr UserData;
    public B3Transform Transform;
    public B3BodyId BodyId;
    [MarshalAs(UnmanagedType.I1)] public bool FellAsleep;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3BodyEvents
{
    public IntPtr MoveEvents;
    public int MoveCount;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3SensorBeginTouchEvent
{
    public B3ShapeId SensorShapeId;
    public B3ShapeId VisitorShapeId;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3SensorEndTouchEvent
{
    public B3ShapeId SensorShapeId;
    public B3ShapeId VisitorShapeId;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3SensorEvents
{
    public IntPtr BeginEvents;
    public IntPtr EndEvents;
    public int BeginCount;
    public int EndCount;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3ContactBeginTouchEvent
{
    public B3ShapeId ShapeIdA;
    public B3ShapeId ShapeIdB;
    public B3ContactId ContactId;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3ContactEndTouchEvent
{
    public B3ShapeId ShapeIdA;
    public B3ShapeId ShapeIdB;
    public B3ContactId ContactId;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3ContactHitEvent
{
    public B3ShapeId ShapeIdA;
    public B3ShapeId ShapeIdB;
    public B3ContactId ContactId;
    public B3Vec3 Point;
    public B3Vec3 Normal;
    public float ApproachSpeed;
    public ulong UserMaterialIdA;
    public ulong UserMaterialIdB;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3ContactEvents
{
    public IntPtr BeginEvents;
    public IntPtr EndEvents;
    public IntPtr HitEvents;
    public int BeginCount;
    public int EndCount;
    public int HitCount;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3QueryFilter
{
    public ulong CategoryBits;
    public ulong MaskBits;
    public ulong Id;
    public IntPtr Name;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3MeshDef
{
    public IntPtr Vertices;
    public IntPtr Indices;
    public IntPtr MaterialIndices;
    public float WeldTolerance;
    public int VertexCount;
    public int TriangleCount;
    [MarshalAs(UnmanagedType.I1)] public bool WeldVertices;
    [MarshalAs(UnmanagedType.I1)] public bool UseMedianSplit;
    [MarshalAs(UnmanagedType.I1)] public bool IdentifyEdges;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3HeightFieldDef
{
    public IntPtr Heights;
    public IntPtr MaterialIndices;
    public B3Vec3 Scale;
    public int CountX;
    public int CountZ;
    public float GlobalMinimumHeight;
    public float GlobalMaximumHeight;
    [MarshalAs(UnmanagedType.I1)] public bool ClockwiseWinding;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3JointDef
{
    public IntPtr UserData;
    public B3BodyId BodyIdA;
    public B3BodyId BodyIdB;
    public B3Transform LocalFrameA;
    public B3Transform LocalFrameB;
    public float ForceThreshold;
    public float TorqueThreshold;
    public float ConstraintHertz;
    public float ConstraintDampingRatio;
    public float DrawScale;
    [MarshalAs(UnmanagedType.I1)] public bool CollideConnected;
    public int InternalValue;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3DistanceJointDef
{
    public B3JointDef Base;
    public float Length;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSpring;
    public float LowerSpringForce;
    public float UpperSpringForce;
    public float Hertz;
    public float DampingRatio;
    [MarshalAs(UnmanagedType.I1)] public bool EnableLimit;
    public float MinLength;
    public float MaxLength;
    [MarshalAs(UnmanagedType.I1)] public bool EnableMotor;
    public float MaxMotorForce;
    public float MotorSpeed;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3WeldJointDef
{
    public B3JointDef Base;
    public float LinearHertz;
    public float AngularHertz;
    public float LinearDampingRatio;
    public float AngularDampingRatio;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3ParallelJointDef
{
    public B3JointDef Base;
    public float Hertz;
    public float DampingRatio;
    public float MaxTorque;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3FilterJointDef
{
    public B3JointDef Base;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3MotorJointDef
{
    public B3JointDef Base;
    public B3Vec3 LinearVelocity;
    public float MaxVelocityForce;
    public B3Vec3 AngularVelocity;
    public float MaxVelocityTorque;
    public float LinearHertz;
    public float LinearDampingRatio;
    public float MaxSpringForce;
    public float AngularHertz;
    public float AngularDampingRatio;
    public float MaxSpringTorque;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3PrismaticJointDef
{
    public B3JointDef Base;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSpring;
    public float Hertz;
    public float DampingRatio;
    public float TargetTranslation;
    [MarshalAs(UnmanagedType.I1)] public bool EnableLimit;
    public float LowerTranslation;
    public float UpperTranslation;
    [MarshalAs(UnmanagedType.I1)] public bool EnableMotor;
    public float MaxMotorForce;
    public float MotorSpeed;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3RevoluteJointDef
{
    public B3JointDef Base;
    public float TargetAngle;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSpring;
    public float Hertz;
    public float DampingRatio;
    [MarshalAs(UnmanagedType.I1)] public bool EnableLimit;
    public float LowerAngle;
    public float UpperAngle;
    [MarshalAs(UnmanagedType.I1)] public bool EnableMotor;
    public float MaxMotorTorque;
    public float MotorSpeed;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3SphericalJointDef
{
    public B3JointDef Base;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSpring;
    public float Hertz;
    public float DampingRatio;
    public B3Quat TargetRotation;
    [MarshalAs(UnmanagedType.I1)] public bool EnableConeLimit;
    public float ConeAngle;
    [MarshalAs(UnmanagedType.I1)] public bool EnableTwistLimit;
    public float LowerTwistAngle;
    public float UpperTwistAngle;
    [MarshalAs(UnmanagedType.I1)] public bool EnableMotor;
    public float MaxMotorTorque;
    public B3Vec3 MotorVelocity;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3WheelJointDef
{
    public B3JointDef Base;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSuspensionSpring;
    public float SuspensionHertz;
    public float SuspensionDampingRatio;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSuspensionLimit;
    public float LowerSuspensionLimit;
    public float UpperSuspensionLimit;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSpinMotor;
    public float MaxSpinTorque;
    public float SpinSpeed;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSteering;
    public float SteeringHertz;
    public float SteeringDampingRatio;
    public float TargetSteeringAngle;
    public float MaxSteeringTorque;
    [MarshalAs(UnmanagedType.I1)] public bool EnableSteeringLimit;
    public float LowerSteeringLimit;
    public float UpperSteeringLimit;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3DebugDraw
{
    public IntPtr DrawShapeFcn;
    public IntPtr DrawSegmentFcn;
    public IntPtr DrawTransformFcn;
    public IntPtr DrawPointFcn;
    public IntPtr DrawSphereFcn;
    public IntPtr DrawCapsuleFcn;
    public IntPtr DrawBoundsFcn;
    public IntPtr DrawBoxFcn;
    public IntPtr DrawStringFcn;
    public B3Aabb DrawingBounds;
    public float ForceScale;
    public float JointScale;
    [MarshalAs(UnmanagedType.I1)] public bool DrawShapes;
    [MarshalAs(UnmanagedType.I1)] public bool DrawJoints;
    [MarshalAs(UnmanagedType.I1)] public bool DrawJointExtras;
    [MarshalAs(UnmanagedType.I1)] public bool DrawBounds;
    [MarshalAs(UnmanagedType.I1)] public bool DrawMass;
    [MarshalAs(UnmanagedType.I1)] public bool DrawBodyNames;
    [MarshalAs(UnmanagedType.I1)] public bool DrawContacts;
    public int DrawAnchorA;
    [MarshalAs(UnmanagedType.I1)] public bool DrawGraphColors;
    [MarshalAs(UnmanagedType.I1)] public bool DrawContactFeatures;
    [MarshalAs(UnmanagedType.I1)] public bool DrawContactNormals;
    [MarshalAs(UnmanagedType.I1)] public bool DrawContactForces;
    [MarshalAs(UnmanagedType.I1)] public bool DrawFrictionForces;
    [MarshalAs(UnmanagedType.I1)] public bool DrawIslands;
    public IntPtr Context;
}

[StructLayout(LayoutKind.Sequential)]
internal struct B3TreeStats
{
    public int NodeVisits;
    public int LeafVisits;
}
