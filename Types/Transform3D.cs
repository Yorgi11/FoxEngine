namespace FoxEngine.Types
{
    public struct Transform3D(Vec3 position, Quat rotation, Vec3 scale)
    {
        public Vec3 pos = position;
        public Quat rot = rotation;
        public Vec3 scale = scale;

        public Vec3 Position
        {
            readonly get => pos;
            set => pos = value;
        }

        public Quat Rotation
        {
            readonly get => rot;
            set => rot = value;
        }

        public Vec3 Scale
        {
            readonly get => scale;
            set => scale = value;
        }

        public readonly Mat4 Matrix => Mat4.Trs(pos, rot, scale);
        public readonly Vec3 Up => TransformDirection(Vec3.Up).Normalized;
        public readonly Vec3 Down => TransformDirection(Vec3.Down).Normalized;
        public readonly Vec3 Left => TransformDirection(Vec3.Left).Normalized;
        public readonly Vec3 Right => TransformDirection(Vec3.Right).Normalized;
        public readonly Vec3 Forward => TransformDirection(Vec3.Forward).Normalized;
        public readonly Vec3 Backward => TransformDirection(Vec3.Back).Normalized;

        public static Transform3D Identity => new(Vec3.Zero, Quat.Identity, Vec3.One);

        public Transform3D(Vec3 position)
            : this(position, Quat.Identity, Vec3.One)
        { }

        public Transform3D(Vec3 position, Quat rotation)
            : this(position, rotation, Vec3.One)
        { }

        public readonly Vec3 TransformPoint(Vec3 point)
        {
            Vec4 transformed = Matrix * new Vec4(point.x, point.y, point.z, 1.0f);
            return new Vec3(transformed.x, transformed.y, transformed.z);
        }

        public readonly Vec3 TransformDirection(Vec3 direction)
        {
            Vec4 transformed = (Mat4.Rotate(rot) * Mat4.Scale(scale)) * new Vec4(direction.x, direction.y, direction.z, 0.0f);
            return new Vec3(transformed.x, transformed.y, transformed.z);
        }

        public readonly Vec3 InverseTransformPoint(Vec3 point)
        {
            Vec4 transformed = Matrix.Inverse * new Vec4(point.x, point.y, point.z, 1.0f);
            return new Vec3(transformed.x, transformed.y, transformed.z);
        }

        public readonly Vec3 InverseTransformDirection(Vec3 direction)
        {
            Mat4 inverse = (Mat4.Rotate(rot) * Mat4.Scale(scale)).Inverse;
            Vec4 transformed = inverse * new Vec4(direction.x, direction.y, direction.z, 0.0f);
            return new Vec3(transformed.x, transformed.y, transformed.z);
        }

        public readonly Transform3D Combine(Transform3D child)
        {
            return new Transform3D(
                TransformPoint(child.pos),
                rot * child.rot,
                scale * child.scale);
        }

        public readonly Transform3D Inverse()
        {
            Mat4 inverse = Matrix.Inverse;
            Vec4 origin = inverse * new Vec4(0.0f, 0.0f, 0.0f, 1.0f);

            return new Transform3D(
                new Vec3(origin.x, origin.y, origin.z),
                rot.Inverse,
                new Vec3(
                    scale.x != 0.0f ? 1.0f / scale.x : 0.0f,
                    scale.y != 0.0f ? 1.0f / scale.y : 0.0f,
                    scale.z != 0.0f ? 1.0f / scale.z : 0.0f));
        }

        public static Vec3 operator *(Transform3D transform, Vec3 point)
        {
            return transform.TransformPoint(point);
        }

        public static Transform3D operator *(Transform3D parent, Transform3D child)
        {
            return parent.Combine(child);
        }
    }
}
