using System.Runtime.InteropServices;

namespace FoxEngine.Renderer2D;

internal sealed class GdiCommandList2D : ICommandList2D
{
    private readonly GdiSwapChain2D swapChain;
    private IntPtr hdc;
    private IntPtr windowHdc;
    private IntPtr memoryHdc;
    private IntPtr backBuffer;
    private IntPtr previousBitmap;
    private IntPtr clipRegion;
    private Rect? scissor;

    public GdiCommandList2D(GdiSwapChain2D swapChain)
    {
        this.swapChain = swapChain;
    }

    public void BeginFrame(Color clearColor, bool clearTarget)
    {
        windowHdc = GetDC(swapChain.NativeWindow.Value);
        memoryHdc = CreateCompatibleDC(windowHdc);
        backBuffer = CreateCompatibleBitmap(windowHdc, swapChain.Width, swapChain.Height);
        previousBitmap = SelectObject(memoryHdc, backBuffer);
        hdc = memoryHdc;

        if (clearTarget)
        {
            IntPtr brush = CreateSolidBrush(ToColorRef(clearColor));
            RECT rect = new() { left = 0, top = 0, right = swapChain.Width, bottom = swapChain.Height };
            FillRect(hdc, ref rect, brush);
            DeleteObject(brush);
        }
    }

    public void SetScissor(Rect? scissor)
    {
        if (clipRegion != IntPtr.Zero)
        {
            SelectClipRgn(hdc, IntPtr.Zero);
            DeleteObject(clipRegion);
            clipRegion = IntPtr.Zero;
        }

        this.scissor = scissor;
        if (scissor is null)
            return;

        RECT rect = ToRect(scissor.Value);
        clipRegion = CreateRectRgn(rect.left, rect.top, rect.right, rect.bottom);
        SelectClipRgn(hdc, clipRegion);
    }

    public void SubmitBatch(Batch2D batch, Renderer2DResourceRegistry resources)
    {
        SetScissor(batch.Clip);

        foreach (RenderCommand2D command in batch.Commands)
        {
            switch (command.Kind)
            {
                case RenderCommandKind2D.Image:
                case RenderCommandKind2D.Sprite:
                    if (resources.TryGetImage(command.Image, out Image2D? image))
                        DrawImage(image, command.SourceRect, command.Transform, command.Color);
                    break;
                case RenderCommandKind2D.PolygonFill:
                    if (command.Points is not null)
                        DrawPolygon(command.Points, command.Transform, command.Color);
                    else if (resources.TryGetPolygon(command.Polygon, out VectorPolygon2D? fill))
                        DrawPolygon(fill.Points, command.Transform, command.Color);
                    break;
                case RenderCommandKind2D.PolygonOutline:
                    if (command.Points is not null)
                        DrawPolygonOutline(command.Points, command.Transform, command.Color, command.OutlineThickness);
                    else if (resources.TryGetPolygon(command.Polygon, out VectorPolygon2D? outline))
                        DrawPolygonOutline(outline.Points, command.Transform, command.Color, command.OutlineThickness);
                    break;
                case RenderCommandKind2D.Line:
                    DrawLine(command.LineStart, command.LineEnd, command.Color, command.OutlineThickness);
                    break;
                case RenderCommandKind2D.Text:
                    if (!string.IsNullOrEmpty(command.Text))
                        DrawText(command.Text, command.LineStart, command.Color, command.TextSize, command.FontFamily, command.FontWeight, command.FontItalic);
                    break;
            }
        }
    }

    private void DrawImage(Image2D image, Rect? sourceRect, in Transform2D transform, Color tint)
    {
        Rect src = sourceRect ?? new Rect(0.0f, 0.0f, image.Width, image.Height);
        Vec2 center = transform.pos;
        Vec2 size = transform.scale;
        int left = (int)(center.x - (size.x * 0.5f));
        int top = (int)(center.y - (size.y * 0.5f));
        int width = System.Math.Max(1, (int)MathF.Abs(size.x));
        int height = System.Math.Max(1, (int)MathF.Abs(size.y));

        BITMAPINFO info = BITMAPINFO.Create(image.Width, image.Height);
        byte[] bgra = ToBgra(image.RgbaPixels, tint);
        StretchDIBits(
            hdc,
            left,
            top,
            width,
            height,
            (int)src.X,
            image.Height - (int)(src.Y + src.Height),
            System.Math.Max(1, (int)src.Width),
            System.Math.Max(1, (int)src.Height),
            bgra,
            ref info,
            0,
            0x00CC0020);
    }

    private void DrawPolygon(IReadOnlyList<Vec2> points, in Transform2D transform, Color color)
    {
        if (points.Count < 3)
            return;

        POINT[] transformed = TransformPoints(points, transform);
        IntPtr brush = CreateSolidBrush(ToColorRef(color));
        IntPtr oldBrush = SelectObject(hdc, brush);
        Polygon(hdc, transformed, transformed.Length);
        SelectObject(hdc, oldBrush);
        DeleteObject(brush);
    }

    private void DrawPolygonOutline(IReadOnlyList<Vec2> points, in Transform2D transform, Color color, float thickness)
    {
        if (points.Count < 2)
            return;

        POINT[] transformed = TransformPoints(points, transform);
        IntPtr pen = CreatePen(0, System.Math.Max(1, (int)thickness), ToColorRef(color));
        IntPtr oldPen = SelectObject(hdc, pen);
        Polyline(hdc, transformed, transformed.Length);
        MoveToEx(hdc, transformed[^1].x, transformed[^1].y, IntPtr.Zero);
        LineTo(hdc, transformed[0].x, transformed[0].y);
        SelectObject(hdc, oldPen);
        DeleteObject(pen);
    }

    private void DrawLine(Vec2 start, Vec2 end, Color color, float thickness)
    {
        IntPtr pen = CreatePen(0, System.Math.Max(1, (int)thickness), ToColorRef(color));
        IntPtr oldPen = SelectObject(hdc, pen);
        MoveToEx(hdc, (int)start.x, (int)start.y, IntPtr.Zero);
        LineTo(hdc, (int)end.x, (int)end.y);
        SelectObject(hdc, oldPen);
        DeleteObject(pen);
    }

    private void DrawText(string text, Vec2 position, Color color, float size, string? fontFamily, int weight, bool italic)
    {
        int height = -System.Math.Max(1, (int)MathF.Round(size));
        IntPtr font = CreateFontW(
            height,
            0,
            0,
            0,
            weight <= 0 ? 400 : weight,
            italic ? 1U : 0U,
            0,
            0,
            1,
            0,
            0,
            5,
            0,
            string.IsNullOrWhiteSpace(fontFamily) ? "Segoe UI" : fontFamily);

        IntPtr oldFont = SelectObject(hdc, font);
        uint oldColor = SetTextColor(hdc, ToColorRef(color));
        int oldBkMode = SetBkMode(hdc, 1);

        TextOutW(hdc, (int)position.x, (int)position.y, text, text.Length);

        SetBkMode(hdc, oldBkMode);
        SetTextColor(hdc, oldColor);
        SelectObject(hdc, oldFont);
        DeleteObject(font);
    }

    public void EndFrame()
    {
        if (windowHdc != IntPtr.Zero && memoryHdc != IntPtr.Zero)
            BitBlt(windowHdc, 0, 0, swapChain.Width, swapChain.Height, memoryHdc, 0, 0, 0x00CC0020);

        if (memoryHdc != IntPtr.Zero)
        {
            if (clipRegion != IntPtr.Zero)
            {
                SelectClipRgn(memoryHdc, IntPtr.Zero);
                DeleteObject(clipRegion);
            }

            if (previousBitmap != IntPtr.Zero)
                SelectObject(memoryHdc, previousBitmap);
            if (backBuffer != IntPtr.Zero)
                DeleteObject(backBuffer);
            DeleteDC(memoryHdc);
        }

        if (windowHdc != IntPtr.Zero)
        {
            ReleaseDC(swapChain.NativeWindow.Value, windowHdc);
        }

        hdc = IntPtr.Zero;
        windowHdc = IntPtr.Zero;
        memoryHdc = IntPtr.Zero;
        backBuffer = IntPtr.Zero;
        previousBitmap = IntPtr.Zero;
        clipRegion = IntPtr.Zero;
    }

    public void Dispose()
    {
        EndFrame();
    }

    private POINT[] TransformPoints(IReadOnlyList<Vec2> points, Transform2D transform)
    {
        POINT[] output = new POINT[points.Count];
        for (int i = 0; i < points.Count; i++)
        {
            Vec2 point = transform.TransformPoint(points[i]);
            output[i] = new POINT { x = (int)point.x, y = (int)point.y };
        }
        return output;
    }

    private static byte[] ToBgra(byte[] rgba, Color tint)
    {
        byte[] bgra = new byte[rgba.Length];
        for (int i = 0; i < rgba.Length; i += 4)
        {
            bgra[i] = (byte)System.Math.Clamp(rgba[i + 2] * tint.b, 0.0f, 255.0f);
            bgra[i + 1] = (byte)System.Math.Clamp(rgba[i + 1] * tint.g, 0.0f, 255.0f);
            bgra[i + 2] = (byte)System.Math.Clamp(rgba[i] * tint.r, 0.0f, 255.0f);
            bgra[i + 3] = (byte)System.Math.Clamp(rgba[i + 3] * tint.a, 0.0f, 255.0f);
        }
        return bgra;
    }

    private static uint ToColorRef(Color color)
    {
        byte r = (byte)System.Math.Clamp(color.r * 255.0f, 0.0f, 255.0f);
        byte g = (byte)System.Math.Clamp(color.g * 255.0f, 0.0f, 255.0f);
        byte b = (byte)System.Math.Clamp(color.b * 255.0f, 0.0f, 255.0f);
        return (uint)(r | (g << 8) | (b << 16));
    }

    private static RECT ToRect(Rect rect)
    {
        return new RECT
        {
            left = (int)MathF.Floor(rect.Left),
            top = (int)MathF.Floor(rect.Bottom),
            right = (int)MathF.Ceiling(rect.Right),
            bottom = (int)MathF.Ceiling(rect.Top)
        };
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int x; public int y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int left; public int top; public int right; public int bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth;
        public int biHeight;
        public ushort biPlanes;
        public ushort biBitCount;
        public uint biCompression;
        public uint biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public uint biClrUsed;
        public uint biClrImportant;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFO
    {
        public BITMAPINFOHEADER bmiHeader;
        public uint bmiColors;

        public static BITMAPINFO Create(int width, int height)
        {
            return new BITMAPINFO
            {
                bmiHeader = new BITMAPINFOHEADER
                {
                    biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>(),
                    biWidth = width,
                    biHeight = -height,
                    biPlanes = 1,
                    biBitCount = 32,
                    biCompression = 0
                }
            };
        }
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
    [DllImport("user32.dll")]
    private static extern int FillRect(IntPtr hdc, ref RECT rect, IntPtr brush);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateSolidBrush(uint color);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreatePen(int style, int width, uint color);
    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateFontW(int height, int width, int escapement, int orientation, int weight, uint italic, uint underline, uint strikeOut, uint charSet, uint outputPrecision, uint clipPrecision, uint quality, uint pitchAndFamily, string faceName);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int width, int height);
    [DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hdc);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateRectRgn(int left, int top, int right, int bottom);
    [DllImport("gdi32.dll")]
    private static extern int SelectClipRgn(IntPtr hdc, IntPtr region);
    [DllImport("gdi32.dll")]
    private static extern uint SetTextColor(IntPtr hdc, uint color);
    [DllImport("gdi32.dll")]
    private static extern int SetBkMode(IntPtr hdc, int mode);
    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern bool TextOutW(IntPtr hdc, int x, int y, string text, int count);
    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr hdcDest, int xDest, int yDest, int width, int height, IntPtr hdcSrc, int xSrc, int ySrc, uint rop);
    [DllImport("gdi32.dll")]
    private static extern bool Polygon(IntPtr hdc, POINT[] points, int count);
    [DllImport("gdi32.dll")]
    private static extern bool Polyline(IntPtr hdc, POINT[] points, int count);
    [DllImport("gdi32.dll")]
    private static extern bool MoveToEx(IntPtr hdc, int x, int y, IntPtr previous);
    [DllImport("gdi32.dll")]
    private static extern bool LineTo(IntPtr hdc, int x, int y);
    [DllImport("gdi32.dll")]
    private static extern int StretchDIBits(IntPtr hdc, int xDest, int yDest, int destWidth, int destHeight, int xSrc, int ySrc, int srcWidth, int srcHeight, byte[] bits, ref BITMAPINFO bitmapInfo, uint usage, uint rop);
}
