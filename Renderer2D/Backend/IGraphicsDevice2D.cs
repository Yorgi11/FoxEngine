namespace FoxEngine.Renderer2D;

internal interface IGraphicsDevice2D : IDisposable
{
    ISwapChain2D SwapChain { get; }
    ICommandList2D CreateCommandList();
    void Present();
}

internal interface ISwapChain2D : IDisposable
{
    int Width { get; }
    int Height { get; }
    void Resize(int width, int height);
}

internal interface ICommandList2D : IDisposable
{
    void BeginFrame(Color clearColor, bool clearTarget);
    void SetScissor(Rect? scissor);
    void SubmitBatch(Batch2D batch, Renderer2DResourceRegistry resources);
    void EndFrame();
}
