namespace FoxEngine.UI;

public sealed class UiContext
{
    internal UiContext(UiSystem system)
    {
        System = system;
    }

    public UiSystem System { get; }
    public UiTheme Theme => System.Theme;
}
