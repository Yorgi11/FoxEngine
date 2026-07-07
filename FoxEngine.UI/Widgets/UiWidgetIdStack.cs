namespace FoxEngine.UI;

public sealed class UiWidgetIdStack
{
    private readonly Stack<ulong> scopes = new();

    public ulong CurrentScope => scopes.Count > 0 ? scopes.Peek() : UiHash.Seed;

    public void Push(string id)
    {
        scopes.Push(UiHash.Combine(CurrentScope, id));
    }

    public void Pop()
    {
        if (scopes.Count == 0)
            throw new InvalidOperationException("Ui.PopId was called with an empty ID stack.");

        scopes.Pop();
    }

    public void Clear()
    {
        scopes.Clear();
    }
}
