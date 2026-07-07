using System.Runtime.InteropServices;

namespace FoxEngine.Physics3D.Box3D.Native;

// Verified against native/box3d/src/include/box3d/id.h in Box3D v0.1.0.
[StructLayout(LayoutKind.Sequential)]
internal readonly record struct B3WorldId(ushort Index1, ushort Generation)
{
    public bool IsNull => Index1 == 0;
    public override string ToString() => $"b3WorldId({Index1}:{Generation})";
}

[StructLayout(LayoutKind.Sequential)]
internal readonly record struct B3BodyId(int Index1, ushort World0, ushort Generation)
{
    public bool IsNull => Index1 == 0;
    public ulong Packed => ((ulong)(uint)Index1 << 32) | ((ulong)World0 << 16) | Generation;
    public override string ToString() => $"b3BodyId({Index1}:{World0}:{Generation})";
}

[StructLayout(LayoutKind.Sequential)]
internal readonly record struct B3ShapeId(int Index1, ushort World0, ushort Generation)
{
    public bool IsNull => Index1 == 0;
    public ulong Packed => ((ulong)(uint)Index1 << 32) | ((ulong)World0 << 16) | Generation;
    public override string ToString() => $"b3ShapeId({Index1}:{World0}:{Generation})";
}

[StructLayout(LayoutKind.Sequential)]
internal readonly record struct B3JointId(int Index1, ushort World0, ushort Generation)
{
    public bool IsNull => Index1 == 0;
    public ulong Packed => ((ulong)(uint)Index1 << 32) | ((ulong)World0 << 16) | Generation;
    public override string ToString() => $"b3JointId({Index1}:{World0}:{Generation})";
}

[StructLayout(LayoutKind.Sequential)]
internal readonly record struct B3ContactId(int Index1, ushort World0, short Padding, uint Generation)
{
    public bool IsNull => Index1 == 0;
    public override string ToString() => $"b3ContactId({Index1}:{World0}:{Generation})";
}
