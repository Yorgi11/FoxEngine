namespace FoxEngine.Renderer2D;

internal static class BatchBuilder2D
{
    public static IReadOnlyList<Batch2D> Build(IReadOnlyList<RenderCommand2D> commands)
    {
        List<Batch2D> batches = new();
        List<RenderCommand2D> current = new();
        Rect? currentClip = null;
        uint currentTexture = 0;
        bool hasCurrent = false;

        foreach (RenderCommand2D command in commands)
        {
            uint texture = command.Image.Id;
            bool sameClip = Nullable.Equals(currentClip, command.Clip);
            bool sameTexture = currentTexture == texture;

            if (hasCurrent && (!sameClip || !sameTexture))
            {
                batches.Add(new Batch2D { Commands = current.ToArray(), Clip = currentClip, TextureId = currentTexture });
                current.Clear();
            }

            current.Add(command);
            currentClip = command.Clip;
            currentTexture = texture;
            hasCurrent = true;
        }

        if (current.Count > 0)
            batches.Add(new Batch2D { Commands = current.ToArray(), Clip = currentClip, TextureId = currentTexture });

        return batches;
    }
}
