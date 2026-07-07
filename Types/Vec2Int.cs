namespace FoxEngine.Types;

public struct Vec2Int(int x, int y)
{
    public int x = x;
    public int y = y;

    public int X
    {
        readonly get => x;
        set => x = value;
    }

    public int Y
    {
        readonly get => y;
        set => y = value;
    }

    public readonly int LengthSquared => (x * x) + (y * y);

    public static Vec2Int Zero => new(0, 0);
    public static Vec2Int One => new(1, 1);
    public static Vec2Int Up => new(0, 1);
    public static Vec2Int Down => new(0, -1);
    public static Vec2Int Left => new(-1, 0);
    public static Vec2Int Right => new(1, 0);

    public Vec2Int(int value)
        : this(value, value)
    {
    }

    public readonly Vec2 ToVec2() => new(x, y);

    public static Vec2Int operator +(Vec2Int value) => value;

    public static Vec2Int operator -(Vec2Int value) => new(-value.x, -value.y);

    public static Vec2Int operator +(Vec2Int left, Vec2Int right) => new(left.x + right.x, left.y + right.y);

    public static Vec2Int operator -(Vec2Int left, Vec2Int right) => new(left.x - right.x, left.y - right.y);

    public static Vec2Int operator *(Vec2Int left, Vec2Int right) => new(left.x * right.x, left.y * right.y);

    public static Vec2Int operator *(Vec2Int value, int scalar) => new(value.x * scalar, value.y * scalar);

    public static Vec2Int operator *(int scalar, Vec2Int value) => value * scalar;

    public static Vec2Int operator /(Vec2Int left, Vec2Int right) => new(left.x / right.x, left.y / right.y);

    public static Vec2Int operator /(Vec2Int value, int scalar) => new(value.x / scalar, value.y / scalar);

    public static implicit operator Vec2(Vec2Int value) => new(value.x, value.y);

    public static explicit operator Vec2Int(Vec2 value) => new((int)value.x, (int)value.y);
}
