namespace FoxEngine.Types
{
    public struct Transform2D(Vec2 position, float rotation, Vec2 scale)
    {
        public Vec2 pos = position;
        public float rot = rotation;
        public Vec2 scale = scale;

        public Vec2 Position
        {
            readonly get => pos;
            set => pos = value;
        }

        public float Rotation
        {
            readonly get => rot;
            set => rot = value;
        }

        public Vec2 Scale
        {
            readonly get => scale;
            set => scale = value;
        }

        public readonly Mat3 Matrix => Mat3.Translate(pos) * Mat3.Rotate(rot) * Mat3.Scale(scale);
        public readonly Vec2 Right => TransformDirection(Vec2.Right).Normalized;
        public readonly Vec2 Left => TransformDirection(Vec2.Left).Normalized;
        public readonly Vec2 Up => TransformDirection(Vec2.Up).Normalized;
        public readonly Vec2 Down => TransformDirection(Vec2.Down).Normalized;

        public static Transform2D Identity => new(Vec2.Zero, 0.0f, Vec2.One);

        public Transform2D(Vec2 position)
            : this(position, 0.0f, Vec2.One)
        { }

        public Transform2D(Vec2 position, float rotation)
            : this(position, rotation, Vec2.One)
        { }

        public readonly Vec2 TransformPoint(Vec2 point)
        {
            Vec3 transformed = Matrix * new Vec3(point.x, point.y, 1.0f);
            return new Vec2(transformed.x, transformed.y);
        }

        public readonly Vec2 TransformDirection(Vec2 direction)
        {
            Vec3 transformed = (Mat3.Rotate(rot) * Mat3.Scale(scale)) * new Vec3(direction.x, direction.y, 0.0f);
            return new Vec2(transformed.x, transformed.y);
        }

        public readonly Vec2 InverseTransformPoint(Vec2 point)
        {
            Vec3 transformed = Matrix.Inverse * new Vec3(point.x, point.y, 1.0f);
            return new Vec2(transformed.x, transformed.y);
        }

        public readonly Vec2 InverseTransformDirection(Vec2 direction)
        {
            Mat3 inverse = (Mat3.Rotate(rot) * Mat3.Scale(scale)).Inverse;
            Vec3 transformed = inverse * new Vec3(direction.x, direction.y, 0.0f);
            return new Vec2(transformed.x, transformed.y);
        }

        public readonly Transform2D Combine(Transform2D child)
        {
            return new Transform2D(
                TransformPoint(child.pos),
                rot + child.rot,
                scale * child.scale);
        }

        public readonly Transform2D Inverse()
        {
            Mat3 inverse = Matrix.Inverse;
            Vec3 origin = inverse * new Vec3(0.0f, 0.0f, 1.0f);

            return new Transform2D(
                new Vec2(origin.x, origin.y),
                -rot,
                new Vec2(
                    scale.x != 0.0f ? 1.0f / scale.x : 0.0f,
                    scale.y != 0.0f ? 1.0f / scale.y : 0.0f));
        }

        public static Vec2 operator *(Transform2D transform, Vec2 point)
        {
            return transform.TransformPoint(point);
        }

        public static Transform2D operator *(Transform2D parent, Transform2D child)
        {
            return parent.Combine(child);
        }
    }
}
