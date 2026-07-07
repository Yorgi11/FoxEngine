namespace FoxEngine.Renderer2D;

internal sealed class RenderQueue2D
{
    private readonly List<RenderCommand2D> commands = new();
    private ulong submissionIndex;

    public int Count => commands.Count;

    public ulong Enqueue(RenderCommand2D command)
    {
        RenderCommand2D queued = command with { SubmissionIndex = submissionIndex++ };
        commands.Add(queued);
        return queued.SubmissionIndex;
    }

    public IReadOnlyList<RenderCommand2D> DrainSorted()
    {
        RenderCommand2D[] sorted = commands
            .OrderBy(c => c.Layer)
            .ThenBy(c => c.Image.Id)
            .ThenBy(c => c.SubmissionIndex)
            .ToArray();

        commands.Clear();
        return sorted;
    }

    public void Clear()
    {
        commands.Clear();
        submissionIndex = 0;
    }
}
