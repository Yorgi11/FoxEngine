using System.Globalization;

namespace FoxEngine.UI;

public static class UiRichTextParser
{
    public static IReadOnlyList<UiRichTextRun> Parse(string markup, UiTextStyle baseStyle)
    {
        if (string.IsNullOrEmpty(markup))
            return Array.Empty<UiRichTextRun>();

        List<UiRichTextRun> runs = [];
        Stack<UiTextStyle> styles = new();
        UiTextStyle current = baseStyle;
        int start = 0;

        for (int i = 0; i < markup.Length; i++)
        {
            if (markup[i] != '[')
                continue;

            int close = markup.IndexOf(']', i + 1);
            if (close < 0)
                continue;

            string tag = markup.Substring(i + 1, close - i - 1);
            if (!TryApplyTag(tag, current, out UiTextStyle next, out bool pop))
                continue;

            AddText(markup.Substring(start, i - start), current, runs);
            if (pop)
                current = styles.Count > 0 ? styles.Pop() : baseStyle;
            else
            {
                styles.Push(current);
                current = next;
            }

            i = close;
            start = close + 1;
        }

        AddText(markup.Substring(start), current, runs);
        return runs;
    }

    private static bool TryApplyTag(string tag, UiTextStyle current, out UiTextStyle next, out bool pop)
    {
        next = current;
        pop = false;

        if (tag.StartsWith("/", StringComparison.Ordinal))
        {
            pop = true;
            return true;
        }

        if (string.Equals(tag, "b", StringComparison.OrdinalIgnoreCase))
        {
            next = current with { Weight = 700 };
            return true;
        }

        if (string.Equals(tag, "i", StringComparison.OrdinalIgnoreCase))
        {
            next = current with { Italic = true };
            return true;
        }

        if (tag.StartsWith("size=", StringComparison.OrdinalIgnoreCase) &&
            float.TryParse(tag.AsSpan(5), NumberStyles.Float, CultureInfo.InvariantCulture, out float size) &&
            size > 0.0f)
        {
            next = current with { Size = size };
            return true;
        }

        if (tag.StartsWith("color=", StringComparison.OrdinalIgnoreCase) &&
            TryParseColor(tag.Substring(6), out Color color))
        {
            next = current with { Color = color };
            return true;
        }

        if (tag.StartsWith("font=", StringComparison.OrdinalIgnoreCase))
        {
            UiFont font = UiFontRegistry.Shared.RegisterFamily(tag.Substring(5));
            next = current with { Font = font.Handle };
            return true;
        }

        return false;
    }

    private static bool TryParseColor(string value, out Color color)
    {
        color = Color.White;
        if (!value.StartsWith("#", StringComparison.Ordinal) || value.Length is not (7 or 9))
            return false;

        if (!byte.TryParse(value.AsSpan(1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte r) ||
            !byte.TryParse(value.AsSpan(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte g) ||
            !byte.TryParse(value.AsSpan(5, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
        {
            return false;
        }

        byte a = 255;
        if (value.Length == 9 &&
            !byte.TryParse(value.AsSpan(7, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out a))
        {
            return false;
        }

        color = new Color(r / 255.0f, g / 255.0f, b / 255.0f, a / 255.0f);
        return true;
    }

    private static void AddText(string text, UiTextStyle style, List<UiRichTextRun> runs)
    {
        if (string.IsNullOrEmpty(text))
            return;

        runs.Add(new UiRichTextRun { Text = text, Style = style });
    }
}
