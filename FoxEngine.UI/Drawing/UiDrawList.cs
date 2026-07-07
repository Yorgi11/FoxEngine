namespace FoxEngine.UI;

public sealed class UiDrawList
{
    internal UiCommandBuffer Buffer { get; } = new();
}
