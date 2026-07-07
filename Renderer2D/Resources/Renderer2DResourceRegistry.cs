using FoxEngine.Contracts.Graphics;

namespace FoxEngine.Renderer2D;

internal sealed class Renderer2DResourceRegistry
{
    private uint nextImageId = 1;
    private uint nextSpriteId = 1;
    private uint nextPolygonId = 1;
    private readonly Dictionary<ImageHandle, Image2D> images = new();
    private readonly Dictionary<SpriteHandle, Sprite2D> sprites = new();
    private readonly Dictionary<PolygonHandle, VectorPolygon2D> polygons = new();

    public ImageHandle CreateImage(Image2D image)
    {
        ImageHandle handle = new(nextImageId++);
        images.Add(handle, image);
        return handle;
    }

    public bool TryGetImage(ImageHandle handle, out Image2D image)
    {
        return images.TryGetValue(handle, out image!);
    }

    public SpriteHandle CreateSprite(Sprite2D sprite)
    {
        SpriteHandle handle = new(nextSpriteId++);
        sprites.Add(handle, sprite);
        return handle;
    }

    public bool TryGetSprite(SpriteHandle handle, out Sprite2D sprite)
    {
        return sprites.TryGetValue(handle, out sprite!);
    }

    public PolygonHandle CreatePolygon(VectorPolygon2D polygon)
    {
        PolygonHandle handle = new(nextPolygonId++);
        polygons.Add(handle, polygon);
        return handle;
    }

    public bool TryGetPolygon(PolygonHandle handle, out VectorPolygon2D polygon)
    {
        return polygons.TryGetValue(handle, out polygon!);
    }
}
