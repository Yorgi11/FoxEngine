using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public readonly record struct Render2DBeginInfo
{
    public Camera2DHandle Camera { get; init; }
    public required Vec2 ViewSize { get; init; }
    public Color ClearColor { get; init; }
    public bool ClearTarget { get; init; }
}
