using FoxEngine.Contracts.Windowing;

namespace FoxEngine.Renderer2D;

internal sealed class GdiSwapChain2D : ISwapChain2D
{
    public GdiSwapChain2D(NativeWindowHandle nativeWindow, int width, int height)
    {
        NativeWindow = nativeWindow;
        Width = width;
        Height = height;
    }

    public NativeWindowHandle NativeWindow { get; }
    public int Width { get; private set; }
    public int Height { get; private set; }

    public void Resize(int width, int height)
    {
        Width = System.Math.Max(1, width);
        Height = System.Math.Max(1, height);
    }

    public void Dispose()
    {
    }
}
