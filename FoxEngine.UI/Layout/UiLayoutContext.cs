namespace FoxEngine.UI;

public sealed class UiLayoutContext
{
    public required Rect ContentRect { get; init; }
    public required UiLayoutDirection Direction { get; init; }
    public required float Spacing { get; init; }
    public Vec2 Cursor { get; set; }

    public Rect Next(float width, float height)
    {
        Rect rect = new(Cursor, new Vec2(width, height));
        if (Direction == UiLayoutDirection.Vertical)
            Cursor = new Vec2(Cursor.x, Cursor.y + height + Spacing);
        else
            Cursor = new Vec2(Cursor.x + width + Spacing, Cursor.y);

        return rect;
    }
}
