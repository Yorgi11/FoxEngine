using System.Runtime.InteropServices;
using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Windowing;

namespace FoxEngine.Windowing;

public sealed class WindowSystem : IWindowSystem
{
    private const string WindowClassName = "FoxEngineWindowClass";
    private readonly Dictionary<WindowHandle, IntPtr> windows = new();
    private readonly Dictionary<IntPtr, WindowHandle> handles = new();
    private readonly WndProc wndProc;
    private uint nextId = 1;
    private bool classRegistered;

    public CapabilityId CapabilityId => Capabilities.Windowing;
    public WindowHandle MainWindow { get; private set; }
    public bool IsCloseRequested { get; private set; }
    public WindowState State { get; private set; } = new()
    {
        Width = 0,
        Height = 0,
        Mode = WindowMode.Windowed,
        IsFocused = false,
        IsMinimized = false
    };

    internal Vec2 MousePosition { get; private set; }
    internal Vec2 MouseDelta { get; private set; }
    internal float MouseWheelDelta { get; private set; }

    public event Action<WindowResizeEvent>? Resized;
    public event Action<WindowCloseEvent>? CloseRequested;

    public WindowSystem()
    {
        wndProc = WindowProc;
    }

    public WindowHandle CreateWindow(in WindowDescriptor descriptor)
    {
        if (string.IsNullOrWhiteSpace(descriptor.Title))
            throw new ArgumentException("Window title cannot be empty.", nameof(descriptor));
        if (descriptor.Width <= 0 || descriptor.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(descriptor), "Window size must be greater than zero.");

        RegisterClass();

        WindowHandle handle = new(nextId++);
        uint style = descriptor.Resizable ? 0x00CF0000u : 0x00C80000u;
        IntPtr hwnd = CreateWindowExW(
            0,
            WindowClassName,
            descriptor.Title,
            style,
            unchecked((int)0x80000000),
            unchecked((int)0x80000000),
            descriptor.Width,
            descriptor.Height,
            IntPtr.Zero,
            IntPtr.Zero,
            GetModuleHandleW(null),
            IntPtr.Zero);

        if (hwnd == IntPtr.Zero)
            throw new InvalidOperationException($"Failed to create native window. Win32 error: {Marshal.GetLastWin32Error()}.");

        windows.Add(handle, hwnd);
        handles.Add(hwnd, handle);
        MainWindow = handle;
        State = State with
        {
            Width = descriptor.Width,
            Height = descriptor.Height,
            Mode = descriptor.Mode,
            IsFocused = true
        };

        SetMode(handle, descriptor.Mode);

        if (descriptor.Visible)
            ShowWindow(hwnd, 5);

        return handle;
    }

    public void SetResolution(WindowHandle window, int width, int height)
    {
        IntPtr hwnd = GetHwnd(window);
        if (width <= 0 || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Window resolution must be greater than zero.");

        SetWindowPos(hwnd, IntPtr.Zero, 0, 0, width, height, 0x0002u | 0x0004u);
        State = State with { Width = width, Height = height };
    }

    public void SetMode(WindowHandle window, WindowMode mode)
    {
        _ = GetHwnd(window);
        State = State with { Mode = mode };
    }

    public NativeWindowHandle GetNativeHandle(WindowHandle window)
    {
        return new NativeWindowHandle(GetHwnd(window));
    }

    public GraphicsSurfaceHandle CreateGraphicsSurface(WindowHandle window)
    {
        return new GraphicsSurfaceHandle(GetHwnd(window));
    }

    public void PollEvents()
    {
        MouseDelta = Vec2.Zero;
        MouseWheelDelta = 0.0f;

        while (PeekMessageW(out MSG message, IntPtr.Zero, 0, 0, 1))
        {
            TranslateMessage(ref message);
            DispatchMessageW(ref message);
        }
    }

    internal void DestroyAll()
    {
        foreach (IntPtr hwnd in windows.Values)
            DestroyWindow(hwnd);
        windows.Clear();
        handles.Clear();
    }

    private IntPtr GetHwnd(WindowHandle window)
    {
        if (!window.IsValid || !windows.TryGetValue(window, out IntPtr hwnd))
            throw new ArgumentException("Invalid window handle.", nameof(window));
        return hwnd;
    }

    private void RegisterClass()
    {
        if (classRegistered)
            return;

        WNDCLASSW wndClass = new()
        {
            lpfnWndProc = wndProc,
            hInstance = GetModuleHandleW(null),
            lpszClassName = WindowClassName
        };

        if (RegisterClassW(ref wndClass) == 0)
            throw new InvalidOperationException("Failed to register window class.");

        classRegistered = true;
    }

    private IntPtr WindowProc(IntPtr hwnd, uint message, UIntPtr wParam, IntPtr lParam)
    {
        switch (message)
        {
            case 0x000F:
                BeginPaint(hwnd, out PAINTSTRUCT paint);
                EndPaint(hwnd, ref paint);
                return IntPtr.Zero;

            case 0x0014:
                return new IntPtr(1);

            case 0x0005:
                int width = lParam.ToInt32() & 0xFFFF;
                int height = (lParam.ToInt32() >> 16) & 0xFFFF;
                State = State with { Width = width, Height = height, IsMinimized = width == 0 || height == 0 };
                if (handles.TryGetValue(hwnd, out WindowHandle resizeHandle))
                    Resized?.Invoke(new WindowResizeEvent { Window = resizeHandle, Width = width, Height = height });
                return IntPtr.Zero;

            case 0x0007:
                State = State with { IsFocused = true };
                return IntPtr.Zero;

            case 0x0008:
                State = State with { IsFocused = false };
                return IntPtr.Zero;

            case 0x0200:
                Vec2 oldPosition = MousePosition;
                MousePosition = new Vec2(lParam.ToInt32() & 0xFFFF, (lParam.ToInt32() >> 16) & 0xFFFF);
                MouseDelta += MousePosition - oldPosition;
                return IntPtr.Zero;

            case 0x020A:
                MouseWheelDelta += unchecked((short)((wParam.ToUInt64() >> 16) & 0xFFFF)) / 120.0f;
                return IntPtr.Zero;

            case 0x0010:
                IsCloseRequested = true;
                if (handles.TryGetValue(hwnd, out WindowHandle closeHandle))
                    CloseRequested?.Invoke(new WindowCloseEvent { Window = closeHandle });
                return IntPtr.Zero;
        }

        return DefWindowProcW(hwnd, message, wParam, lParam);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WNDCLASSW
    {
        public uint style;
        public WndProc lpfnWndProc;
        public int cbClsExtra;
        public int cbWndExtra;
        public IntPtr hInstance;
        public IntPtr hIcon;
        public IntPtr hCursor;
        public IntPtr hbrBackground;
        [MarshalAs(UnmanagedType.LPWStr)]
        public string? lpszMenuName;
        [MarshalAs(UnmanagedType.LPWStr)]
        public string lpszClassName;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MSG
    {
        public IntPtr hwnd;
        public uint message;
        public UIntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public int ptX;
        public int ptY;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PAINTSTRUCT
    {
        public IntPtr hdc;
        public bool fErase;
        public int rcPaintLeft;
        public int rcPaintTop;
        public int rcPaintRight;
        public int rcPaintBottom;
        public bool fRestore;
        public bool fIncUpdate;
        public byte rgbReserved0;
        public byte rgbReserved1;
        public byte rgbReserved2;
        public byte rgbReserved3;
        public byte rgbReserved4;
        public byte rgbReserved5;
        public byte rgbReserved6;
        public byte rgbReserved7;
        public byte rgbReserved8;
        public byte rgbReserved9;
        public byte rgbReserved10;
        public byte rgbReserved11;
        public byte rgbReserved12;
        public byte rgbReserved13;
        public byte rgbReserved14;
        public byte rgbReserved15;
        public byte rgbReserved16;
        public byte rgbReserved17;
        public byte rgbReserved18;
        public byte rgbReserved19;
        public byte rgbReserved20;
        public byte rgbReserved21;
        public byte rgbReserved22;
        public byte rgbReserved23;
        public byte rgbReserved24;
        public byte rgbReserved25;
        public byte rgbReserved26;
        public byte rgbReserved27;
        public byte rgbReserved28;
        public byte rgbReserved29;
        public byte rgbReserved30;
        public byte rgbReserved31;
    }

    private delegate IntPtr WndProc(IntPtr hwnd, uint message, UIntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern ushort RegisterClassW(ref WNDCLASSW lpWndClass);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateWindowExW(uint exStyle, string className, string windowName, uint style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

    [DllImport("user32.dll")]
    private static extern IntPtr DefWindowProcW(IntPtr hwnd, uint message, UIntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hwnd, int commandShow);

    [DllImport("user32.dll")]
    private static extern bool PeekMessageW(out MSG message, IntPtr hwnd, uint filterMin, uint filterMax, uint removeMessage);

    [DllImport("user32.dll")]
    private static extern bool TranslateMessage(ref MSG message);

    [DllImport("user32.dll")]
    private static extern IntPtr DispatchMessageW(ref MSG message);

    [DllImport("user32.dll")]
    private static extern IntPtr BeginPaint(IntPtr hwnd, out PAINTSTRUCT paint);

    [DllImport("user32.dll")]
    private static extern bool EndPaint(IntPtr hwnd, ref PAINTSTRUCT paint);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);

    [DllImport("user32.dll")]
    private static extern bool DestroyWindow(IntPtr hwnd);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandleW(string? moduleName);
}
