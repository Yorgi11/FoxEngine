namespace FoxEngine.UI;

public readonly record struct UiSize(float Width, float Height)
{
    public static UiSize Auto => new(0.0f, 0.0f);
}
