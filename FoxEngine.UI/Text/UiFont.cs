using FoxEngine.Contracts.Graphics;

namespace FoxEngine.UI;

public sealed record UiFont
{
    public required UiFontHandle Handle { get; init; }
    public required string FamilyName { get; init; }
    public string? AssetPath { get; init; }
}
