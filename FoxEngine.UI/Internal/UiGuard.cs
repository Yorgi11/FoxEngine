namespace FoxEngine.UI;

internal static class UiGuard
{
    public static void RequireDrawing(bool isDrawing)
    {
        if (!isDrawing)
            throw new InvalidOperationException("UI drawing requires Ui.Begin before Ui.End.");
    }
}
