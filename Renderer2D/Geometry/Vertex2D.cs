namespace FoxEngine.Renderer2D;

internal readonly struct Vertex2D
{
    public readonly Vec2 Position;
    public readonly Vec2 TexCoord;
    public readonly Color Color;

    public Vertex2D(Vec2 position, Vec2 texCoord, Color color)
    {
        Position = position;
        TexCoord = texCoord;
        Color = color;
    }
}
