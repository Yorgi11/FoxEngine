using System.Runtime.InteropServices;

namespace FoxEngine.Physics3D.Box3D.Native;

internal static unsafe class Box3DNative
{
    private const string LibraryName = Box3DNativeLibrary.LibraryName;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate bool OverlapResultCallback(B3ShapeId shapeId, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate float CastResultCallback(
        B3ShapeId shapeId,
        B3Vec3 point,
        B3Vec3 normal,
        float fraction,
        ulong userMaterialId,
        int triangleIndex,
        int childIndex,
        IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public delegate bool DrawShapeCallback(IntPtr userShape, B3Transform transform, uint color, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DrawSegmentCallback(B3Vec3 p1, B3Vec3 p2, uint color, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DrawTransformCallback(B3Transform transform, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DrawPointCallback(B3Vec3 p, float size, uint color, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DrawSphereCallback(B3Vec3 p, float radius, uint color, float alpha, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DrawCapsuleCallback(B3Vec3 p1, B3Vec3 p2, float radius, uint color, float alpha, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DrawBoundsCallback(B3Aabb aabb, uint color, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DrawBoxCallback(B3Vec3 extents, B3Transform transform, uint color, IntPtr context);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void DrawStringCallback(B3Vec3 p, IntPtr text, uint color, IntPtr context);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3WorldDef b3DefaultWorldDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3WorldId b3CreateWorld(in B3WorldDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3DestroyWorld(B3WorldId worldId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool b3World_IsValid(B3WorldId id);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3World_Step(B3WorldId worldId, float timeStep, int subStepCount);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3World_SetWorkerCount(B3WorldId worldId, int count);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int b3World_GetWorkerCount(B3WorldId worldId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3World_Draw(B3WorldId worldId, ref B3DebugDraw draw, ulong maskBits);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr b3CreateRecording(int byteCapacity);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3DestroyRecording(IntPtr recording);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr b3Recording_GetData(IntPtr recording);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int b3Recording_GetSize(IntPtr recording);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3World_StartRecording(B3WorldId worldId, IntPtr recording);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3World_StopRecording(B3WorldId worldId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool b3SaveRecordingToFile(IntPtr recording, [MarshalAs(UnmanagedType.LPUTF8Str)] string path);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr b3LoadRecordingFromFile([MarshalAs(UnmanagedType.LPUTF8Str)] string path);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3TreeStats b3World_OverlapAABB(
        B3WorldId worldId,
        B3Aabb aabb,
        B3QueryFilter filter,
        OverlapResultCallback callback,
        IntPtr context);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3TreeStats b3World_CastRay(
        B3WorldId worldId,
        B3Vec3 origin,
        B3Vec3 translation,
        B3QueryFilter filter,
        CastResultCallback callback,
        IntPtr context);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3BodyEvents b3World_GetBodyEvents(B3WorldId worldId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3SensorEvents b3World_GetSensorEvents(B3WorldId worldId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3ContactEvents b3World_GetContactEvents(B3WorldId worldId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3BodyDef b3DefaultBodyDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3BodyId b3CreateBody(B3WorldId worldId, in B3BodyDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3DestroyBody(B3BodyId bodyId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool b3Body_IsValid(B3BodyId id);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3Transform b3Body_GetTransform(B3BodyId bodyId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3Body_SetTransform(B3BodyId bodyId, B3Vec3 position, B3Quat rotation);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3Vec3 b3Body_GetLinearVelocity(B3BodyId bodyId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3Vec3 b3Body_GetAngularVelocity(B3BodyId bodyId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3Body_SetLinearVelocity(B3BodyId bodyId, B3Vec3 linearVelocity);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3Body_SetAngularVelocity(B3BodyId bodyId, B3Vec3 angularVelocity);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3ShapeDef b3DefaultShapeDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3ShapeId b3CreateSphereShape(B3BodyId bodyId, in B3ShapeDef def, in B3Sphere sphere);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3ShapeId b3CreateCapsuleShape(B3BodyId bodyId, in B3ShapeDef def, in B3Capsule capsule);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3ShapeId b3CreateHullShape(B3BodyId bodyId, in B3ShapeDef def, B3HullData* hull);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3ShapeId b3CreateMeshShape(B3BodyId bodyId, in B3ShapeDef def, IntPtr mesh, B3Vec3 scale);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3ShapeId b3CreateHeightFieldShape(B3BodyId bodyId, in B3ShapeDef def, IntPtr heightField);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr b3CreateMesh(in B3MeshDef def, IntPtr degenerateTriangleIndices, int degenerateCapacity);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3DestroyMesh(IntPtr mesh);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr b3CreateHeightField(in B3HeightFieldDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3DestroyHeightField(IntPtr heightField);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3BoxHull b3MakeBoxHull(float hx, float hy, float hz);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3DestroyShape(B3ShapeId shapeId, [MarshalAs(UnmanagedType.I1)] bool updateBodyMass);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool b3Shape_IsValid(B3ShapeId id);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3Shape_SetFilter(B3ShapeId shapeId, B3Filter filter, [MarshalAs(UnmanagedType.I1)] bool invokeContacts);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool b3IsDoublePrecision();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3DebugDraw b3DefaultDebugDraw();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3ParallelJointDef b3DefaultParallelJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3DistanceJointDef b3DefaultDistanceJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3FilterJointDef b3DefaultFilterJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3MotorJointDef b3DefaultMotorJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3PrismaticJointDef b3DefaultPrismaticJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3RevoluteJointDef b3DefaultRevoluteJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3SphericalJointDef b3DefaultSphericalJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3WeldJointDef b3DefaultWeldJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3WheelJointDef b3DefaultWheelJointDef();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreateParallelJoint(B3WorldId worldId, in B3ParallelJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreateDistanceJoint(B3WorldId worldId, in B3DistanceJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreateFilterJoint(B3WorldId worldId, in B3FilterJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreateMotorJoint(B3WorldId worldId, in B3MotorJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreatePrismaticJoint(B3WorldId worldId, in B3PrismaticJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreateRevoluteJoint(B3WorldId worldId, in B3RevoluteJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreateSphericalJoint(B3WorldId worldId, in B3SphericalJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreateWeldJoint(B3WorldId worldId, in B3WeldJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointId b3CreateWheelJoint(B3WorldId worldId, in B3WheelJointDef def);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void b3DestroyJoint(B3JointId jointId, [MarshalAs(UnmanagedType.I1)] bool wakeAttached);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool b3Joint_IsValid(B3JointId id);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3JointType b3Joint_GetType(B3JointId jointId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3Vec3 b3Joint_GetConstraintForce(B3JointId jointId);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern B3Vec3 b3Joint_GetConstraintTorque(B3JointId jointId);
}
