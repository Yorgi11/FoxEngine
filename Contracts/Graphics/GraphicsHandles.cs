namespace FoxEngine.Contracts.Graphics;

public readonly record struct ImageHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct SpriteHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct PolygonHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct Camera2DHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct UiFontHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct MeshHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct TextureHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct ShaderHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct MaterialHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct Camera3DHandle(uint Id)
{
    public bool IsValid => Id != 0;
}
