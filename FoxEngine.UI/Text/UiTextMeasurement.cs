using System.Globalization;

namespace FoxEngine.UI;

public static class UiTextMeasurement
{
    public static Vec2 Measure(string text, float size)
    {
        if (string.IsNullOrEmpty(text))
            return Vec2.Zero;

        int elements = new StringInfo(text).LengthInTextElements;
        return new Vec2(elements * size * 0.55f, size * 1.2f);
    }

    public static UiTextLayout Layout(IReadOnlyList<UiRichTextRun> runs, float maxWidth)
    {
        List<UiTextLayoutRun> output = [];
        Vec2 cursor = Vec2.Zero;
        float lineHeight = 0.0f;
        float width = 0.0f;

        foreach (UiRichTextRun run in runs)
        {
            foreach (string token in Tokenize(run.Text))
            {
                if (token == "\n")
                {
                    cursor = new Vec2(0.0f, cursor.y + System.Math.Max(lineHeight, run.Style.Size * 1.2f));
                    lineHeight = 0.0f;
                    continue;
                }

                Vec2 size = Measure(token, run.Style.Size);
                if (maxWidth > 0.0f && cursor.x > 0.0f && cursor.x + size.x > maxWidth)
                {
                    cursor = new Vec2(0.0f, cursor.y + System.Math.Max(lineHeight, run.Style.Size * 1.2f));
                    lineHeight = 0.0f;
                    if (token == " ")
                        continue;
                }

                output.Add(new UiTextLayoutRun
                {
                    Text = token,
                    Style = run.Style,
                    Position = cursor
                });
                cursor = new Vec2(cursor.x + size.x, cursor.y);
                lineHeight = System.Math.Max(lineHeight, size.y);
                width = System.Math.Max(width, cursor.x);
            }
        }

        return new UiTextLayout
        {
            Runs = output,
            Size = new Vec2(width, cursor.y + lineHeight)
        };
    }

    private static IReadOnlyList<string> Tokenize(string text)
    {
        List<string> tokens = [];
        List<string> current = [];
        TextElementEnumerator elements = StringInfo.GetTextElementEnumerator(text);

        while (elements.MoveNext())
        {
            string element = elements.GetTextElement();
            if (element == "\r")
                continue;

            if (element == "\n")
            {
                Flush(current, tokens);
                tokens.Add("\n");
                continue;
            }

            if (string.IsNullOrWhiteSpace(element))
            {
                Flush(current, tokens);
                tokens.Add(" ");
                continue;
            }

            current.Add(element);
        }

        Flush(current, tokens);
        return tokens;
    }

    private static void Flush(List<string> current, List<string> tokens)
    {
        if (current.Count == 0)
            return;

        tokens.Add(string.Concat(current));
        current.Clear();
    }
}
