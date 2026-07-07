namespace FoxEngine.UI;

public readonly record struct UiWidgetId(ulong Value)
{
    public bool IsValid => Value != 0;
}
