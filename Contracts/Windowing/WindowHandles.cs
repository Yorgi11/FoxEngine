namespace FoxEngine.Contracts.Windowing;

public readonly record struct WindowHandle(uint Id)
{
    public bool IsValid => Id != 0;
}

public readonly record struct NativeWindowHandle(IntPtr Value)
{
    public bool IsValid => Value != IntPtr.Zero;
}

public readonly record struct GraphicsSurfaceHandle(IntPtr Value)
{
    public bool IsValid => Value != IntPtr.Zero;
}
