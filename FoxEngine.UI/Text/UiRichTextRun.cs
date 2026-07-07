namespace FoxEngine.UI;

public readonly record struct UiRichTextRun
{
    public required string Text { get; init; }
    public required UiTextStyle Style { get; init; }
}
