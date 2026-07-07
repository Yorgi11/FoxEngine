using FoxEngine.Contracts.Windowing;

namespace FoxEngine.Renderer2D;

internal sealed class GdiGraphicsDevice2D : IGraphicsDevice2D
{
    public GdiGraphicsDevice2D(NativeWindowHandle nativeWindow, int width, int height)
    {
        SwapChain = new GdiSwapChain2D(nativeWindow, width, height);
    }

    public ISwapChain2D SwapChain { get; }

    public ICommandList2D CreateCommandList()
    {
        return new GdiCommandList2D((GdiSwapChain2D)SwapChain);
    }

    public void Present()
    {
    }

    public void Dispose()
    {
        SwapChain.Dispose();
    }
}
