using FoxEngine.Contracts.Capabilities;

namespace FoxEngine.Contracts.Windowing;

public interface IWindowSystem : IEngineCapability
{
    WindowHandle MainWindow { get; }
    bool IsCloseRequested { get; }
    WindowState State { get; }

    event Action<WindowResizeEvent>? Resized;
    event Action<WindowCloseEvent>? CloseRequested;

    WindowHandle CreateWindow(in WindowDescriptor descriptor);
    void SetResolution(WindowHandle window, int width, int height);
    void SetMode(WindowHandle window, WindowMode mode);
    NativeWindowHandle GetNativeHandle(WindowHandle window);
    GraphicsSurfaceHandle CreateGraphicsSurface(WindowHandle window);
    void PollEvents();
}
