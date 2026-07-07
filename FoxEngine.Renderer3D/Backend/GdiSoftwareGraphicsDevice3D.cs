using System.Runtime.InteropServices;
using FoxEngine.Contracts.Windowing;

namespace FoxEngine.Renderer3D;

internal sealed class GdiSoftwareGraphicsDevice3D : IGraphicsDevice3D
{
    private readonly NativeWindowHandle window;
    private int[] colorBuffer;
    private float[] depthBuffer;

    public GdiSoftwareGraphicsDevice3D(NativeWindowHandle window, int width, int height)
    {
        this.window = window;
        Width = System.Math.Max(1, width);
        Height = System.Math.Max(1, height);
        colorBuffer = new int[Width * Height];
        depthBuffer = new float[Width * Height];
    }

    public int Width { get; private set; }
    public int Height { get; private set; }

    public void Resize(int width, int height)
    {
        Width = System.Math.Max(1, width);
        Height = System.Math.Max(1, height);
        colorBuffer = new int[Width * Height];
        depthBuffer = new float[Width * Height];
    }

    public void BeginFrame(Color clearColor, bool clearTarget, bool clearDepth)
    {
        if (clearTarget)
            Array.Fill(colorBuffer, ToBgra(clearColor));
        if (clearDepth)
            Array.Fill(depthBuffer, float.PositiveInfinity);
    }

    public void DrawTriangle(in RasterVertex3D a, in RasterVertex3D b, in RasterVertex3D c, Color baseColor, Texture3DResource? texture)
    {
        float minX = MathF.Max(0, MathF.Floor(MathF.Min(a.Screen.x, MathF.Min(b.Screen.x, c.Screen.x))));
        float maxX = MathF.Min(Width - 1, MathF.Ceiling(MathF.Max(a.Screen.x, MathF.Max(b.Screen.x, c.Screen.x))));
        float minY = MathF.Max(0, MathF.Floor(MathF.Min(a.Screen.y, MathF.Min(b.Screen.y, c.Screen.y))));
        float maxY = MathF.Min(Height - 1, MathF.Ceiling(MathF.Max(a.Screen.y, MathF.Max(b.Screen.y, c.Screen.y))));
        float area = Edge(a.Screen, b.Screen, c.Screen);
        if (MathF.Abs(area) <= 0.00001f)
            return;

        for (int y = (int)minY; y <= (int)maxY; y++)
        {
            for (int x = (int)minX; x <= (int)maxX; x++)
            {
                Vec3 p = new(x + 0.5f, y + 0.5f, 0.0f);
                float w0 = Edge(b.Screen, c.Screen, p) / area;
                float w1 = Edge(c.Screen, a.Screen, p) / area;
                float w2 = Edge(a.Screen, b.Screen, p) / area;
                if (w0 < 0.0f || w1 < 0.0f || w2 < 0.0f)
                    continue;

                float depth = (a.Screen.z * w0) + (b.Screen.z * w1) + (c.Screen.z * w2);
                int index = (y * Width) + x;
                if (depth >= depthBuffer[index])
                    continue;

                Vec2 uv = (a.TexCoord * w0) + (b.TexCoord * w1) + (c.TexCoord * w2);
                Color vertex = (a.Color * w0) + (b.Color * w1) + (c.Color * w2);
                float light = System.Math.Clamp((a.Light * w0) + (b.Light * w1) + (c.Light * w2), 0.0f, 1.0f);
                Color textureColor = texture is null ? Color.White : Sample(texture, uv);
                Color final = baseColor * vertex * textureColor * light;
                final.a = 1.0f;
                depthBuffer[index] = depth;
                colorBuffer[index] = ToBgra(final);
            }
        }
    }

    public void EndFrame()
    {
    }

    public void Present()
    {
        if (!window.IsValid)
            return;

        IntPtr hdc = GetDC(window.Value);
        try
        {
            BITMAPINFO info = BITMAPINFO.Create(Width, Height);
            StretchDIBits(hdc, 0, 0, Width, Height, 0, 0, Width, Height, colorBuffer, ref info, 0, 0x00CC0020);
        }
        finally
        {
            ReleaseDC(window.Value, hdc);
        }
    }

    public void Dispose()
    {
    }

    private static float Edge(Vec3 a, Vec3 b, Vec3 c)
    {
        return ((c.x - a.x) * (b.y - a.y)) - ((c.y - a.y) * (b.x - a.x));
    }

    private static Color Sample(Texture3DResource texture, Vec2 uv)
    {
        float u = uv.x - MathF.Floor(uv.x);
        float v = uv.y - MathF.Floor(uv.y);
        int x = System.Math.Clamp((int)(u * texture.Width), 0, texture.Width - 1);
        int y = System.Math.Clamp((int)(v * texture.Height), 0, texture.Height - 1);
        int index = ((y * texture.Width) + x) * 4;
        return new Color(
            texture.Rgba[index] / 255.0f,
            texture.Rgba[index + 1] / 255.0f,
            texture.Rgba[index + 2] / 255.0f,
            texture.Rgba[index + 3] / 255.0f);
    }

    private static int ToBgra(Color color)
    {
        byte r = (byte)System.Math.Clamp(color.r * 255.0f, 0.0f, 255.0f);
        byte g = (byte)System.Math.Clamp(color.g * 255.0f, 0.0f, 255.0f);
        byte b = (byte)System.Math.Clamp(color.b * 255.0f, 0.0f, 255.0f);
        return b | (g << 8) | (r << 16);
    }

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
    [DllImport("gdi32.dll")]
    private static extern int StretchDIBits(IntPtr hdc, int xDest, int yDest, int destWidth, int destHeight, int xSrc, int ySrc, int srcWidth, int srcHeight, int[] bits, ref BITMAPINFO bitmapInfo, uint usage, uint rop);
}
