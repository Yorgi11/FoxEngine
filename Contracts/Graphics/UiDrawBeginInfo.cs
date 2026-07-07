using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public readonly record struct UiDrawBeginInfo
{
    public required Vec2 ViewSize { get; init; }
    public required float DpiScale { get; init; }
}
