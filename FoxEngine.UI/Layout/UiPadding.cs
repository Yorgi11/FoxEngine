namespace FoxEngine.UI;

public readonly record struct UiPadding(float Left, float Top, float Right, float Bottom)
{
    public UiPadding(float value)
        : this(value, value, value, value)
    {
    }
}
