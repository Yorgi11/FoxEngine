using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Diagnostics;
using FoxEngine.Contracts.Graphics;

namespace FoxEngine.Renderer2D;

public sealed class Renderer2D : IRenderer2D, IDisposable
{
    private readonly Renderer2DResourceRegistry resources = new();
    private readonly RenderQueue2D queue = new();
    private readonly Stack<Rect> clipStack = new();
    private readonly Dictionary<Camera2DHandle, Camera2D> cameras = new();
    private readonly IEngineLogger logger;
    private IGraphicsDevice2D? device;
    private Render2DBeginInfo beginInfo;
    private Camera2D currentCamera = Camera2D.Main;
    private bool isDrawing;
    private Renderer2DStats stats;
    private int submittedVertices;
    private int submittedIndices;
    private int skippedInvalidCommands;
    private uint nextCameraId = 1;

    public Renderer2D(IEngineLogger logger)
    {
        this.logger = logger;
    }

    public CapabilityId CapabilityId => Capabilities.Renderer2D;

    internal void Initialize(IGraphicsDevice2D graphicsDevice)
    {
        device = graphicsDevice;
        RegisterCamera(Camera2D.Main);
    }

    public ImageHandle CreateImage(int width, int height, ReadOnlySpan<byte> rgbaPixels)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Image dimensions must be greater than zero.");

        int expectedBytes = width * height * 4;
        if (rgbaPixels.Length != expectedBytes)
            throw new ArgumentException($"RGBA pixel data must be exactly {expectedBytes} bytes.", nameof(rgbaPixels));

        return resources.CreateImage(new Image2D
        {
            Width = width,
            Height = height,
            RgbaPixels = rgbaPixels.ToArray()
        });
    }

    public SpriteHandle CreateSprite(ImageHandle image, Rect sourceRect, Vec2 pivot, float pixelsPerUnit = 1.0f)
    {
        if (!resources.TryGetImage(image, out _))
            throw new ArgumentException("Invalid image handle.", nameof(image));

        return resources.CreateSprite(new Sprite2D
        {
            Image = image,
            SourceRect = sourceRect,
            Pivot = pivot,
            PixelsPerUnit = pixelsPerUnit
        });
    }

    public PolygonHandle CreatePolygon(IReadOnlyList<Vec2> points)
    {
        List<Vertex2D> vertices = new();
        List<ushort> indices = new();
        if (!PolygonTriangulator.TryTriangulate(points, vertices, indices, Color.White, out string? error))
            throw new ArgumentException(error, nameof(points));

        return resources.CreatePolygon(new VectorPolygon2D
        {
            Points = points.ToArray(),
            Vertices = vertices.ToArray(),
            Indices = indices.ToArray()
        });
    }

    public PolygonHandle CreatePolygon(RenderPolygon2D polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);
        return CreatePolygon(polygon.Points);
    }

    public Camera2D CreateCamera(Vec2 position, Vec2 viewSize, float zoom = 1.0f)
    {
        Camera2D camera = Camera2D.Create(position, viewSize, zoom);
        RegisterCamera(camera);
        return camera;
    }

    public void SetCamera(Camera2D camera)
    {
        ArgumentNullException.ThrowIfNull(camera);
        RegisterCamera(camera);
        currentCamera = camera;
    }

    public void Begin(in Render2DBeginInfo beginInfo)
    {
        if (isDrawing)
            throw new InvalidOperationException("Renderer2D.Begin was called while already drawing.");

        if (device is null)
            throw new InvalidOperationException("Renderer2D has not been initialized.");

        this.beginInfo = beginInfo;
        if (beginInfo.Camera.IsValid && cameras.TryGetValue(beginInfo.Camera, out Camera2D? selectedCamera))
            currentCamera = selectedCamera;
        else if (!currentCamera.Handle.IsValid)
            RegisterCamera(currentCamera);

        if (currentCamera.ViewSize.LengthSquared == 0.0f)
            currentCamera.ViewSize = beginInfo.ViewSize;

        queue.Clear();
        clipStack.Clear();
        submittedVertices = 0;
        submittedIndices = 0;
        skippedInvalidCommands = 0;
        isDrawing = true;
    }

    public void DrawImage(ImageHandle image, in Transform2D transform, in DrawImageOptions options)
    {
        EnsureDrawing();
        if (!resources.TryGetImage(image, out Image2D? resource))
        {
            skippedInvalidCommands++;
            logger.Log(EngineLogLevel.Warning, $"Skipping invalid image handle '{image.Id}'.");
            return;
        }

        queue.Enqueue(new RenderCommand2D
        {
            Kind = RenderCommandKind2D.Image,
            Image = image,
            Transform = ApplyCamera(transform),
            Color = options.Tint.a == 0.0f && options.Tint.r == 0.0f && options.Tint.g == 0.0f && options.Tint.b == 0.0f ? Color.White : options.Tint,
            SourceRect = new Rect(0.0f, 0.0f, resource.Width, resource.Height),
            Clip = CurrentClip,
            Layer = options.Layer
        });
        submittedVertices += 4;
        submittedIndices += 6;
    }

    public void DrawSprite(SpriteHandle sprite, in Transform2D transform, in DrawSpriteOptions options)
    {
        EnsureDrawing();
        if (!resources.TryGetSprite(sprite, out Sprite2D? resource))
        {
            skippedInvalidCommands++;
            logger.Log(EngineLogLevel.Warning, $"Skipping invalid sprite handle '{sprite.Id}'.");
            return;
        }

        Rect source = resource.SourceRect;
        if (options.FlipX)
            source = new Rect(source.Right, source.Y, -source.Width, source.Height);
        if (options.FlipY)
            source = new Rect(source.X, source.Top, source.Width, -source.Height);

        queue.Enqueue(new RenderCommand2D
        {
            Kind = RenderCommandKind2D.Sprite,
            Image = resource.Image,
            Sprite = sprite,
            Transform = ApplyCamera(transform),
            Color = options.Tint.a == 0.0f && options.Tint.r == 0.0f && options.Tint.g == 0.0f && options.Tint.b == 0.0f ? resource.Tint : resource.Tint * options.Tint,
            SourceRect = source,
            Clip = CurrentClip,
            Layer = options.Layer
        });
        submittedVertices += 4;
        submittedIndices += 6;
    }

    public void DrawPolygon(PolygonHandle polygon, in Transform2D transform, in DrawPolygonOptions options)
    {
        EnsureDrawing();
        if (!resources.TryGetPolygon(polygon, out VectorPolygon2D? resource))
        {
            skippedInvalidCommands++;
            logger.Log(EngineLogLevel.Warning, $"Skipping invalid polygon handle '{polygon.Id}'.");
            return;
        }

        if (options.FillMode is PolygonFillMode.Fill or PolygonFillMode.FillAndOutline)
        {
            queue.Enqueue(new RenderCommand2D
            {
                Kind = RenderCommandKind2D.PolygonFill,
                Polygon = polygon,
                Transform = ApplyCamera(transform),
                Color = options.FillColor,
                Clip = CurrentClip,
                Layer = options.Layer
            });
        }

        if (options.FillMode is PolygonFillMode.Outline or PolygonFillMode.FillAndOutline)
        {
            queue.Enqueue(new RenderCommand2D
            {
                Kind = RenderCommandKind2D.PolygonOutline,
                Polygon = polygon,
                Transform = ApplyCamera(transform),
                Color = options.OutlineColor,
                Clip = CurrentClip,
                Layer = options.Layer,
                OutlineThickness = options.OutlineThickness <= 0.0f ? 1.0f : options.OutlineThickness
            });
        }

        submittedVertices += resource.Vertices.Count;
        submittedIndices += resource.Indices.Count;
    }

    public void DrawPolygon(RenderPolygon2D polygon, in Transform2D transform, in DrawPolygonOptions options)
    {
        EnsureDrawing();
        ArgumentNullException.ThrowIfNull(polygon);

        if (options.FillMode is PolygonFillMode.Fill or PolygonFillMode.FillAndOutline)
        {
            queue.Enqueue(new RenderCommand2D
            {
                Kind = RenderCommandKind2D.PolygonFill,
                Points = polygon.Points,
                Transform = ApplyCamera(transform),
                Color = options.FillColor,
                Clip = CurrentClip,
                Layer = options.Layer
            });
        }

        if (options.FillMode is PolygonFillMode.Outline or PolygonFillMode.FillAndOutline)
        {
            queue.Enqueue(new RenderCommand2D
            {
                Kind = RenderCommandKind2D.PolygonOutline,
                Points = polygon.Points,
                Transform = ApplyCamera(transform),
                Color = options.OutlineColor,
                Clip = CurrentClip,
                Layer = options.Layer,
                OutlineThickness = options.OutlineThickness <= 0.0f ? 1.0f : options.OutlineThickness
            });
        }

        submittedVertices += polygon.Points.Count;
        submittedIndices += System.Math.Max(0, (polygon.Points.Count - 2) * 3);
    }

    public void DrawLine(Vec2 start, Vec2 end, in DrawLineOptions options)
    {
        EnsureDrawing();
        queue.Enqueue(new RenderCommand2D
        {
            Kind = RenderCommandKind2D.Line,
            Transform = Transform2D.Identity,
            LineStart = WorldToScreen(start),
            LineEnd = WorldToScreen(end),
            Color = options.Color,
            Clip = CurrentClip,
            Layer = options.Layer,
            OutlineThickness = options.Thickness <= 0.0f ? 1.0f : options.Thickness
        });
        submittedVertices += 2;
        submittedIndices += 2;
    }

    public void DrawText(string text, Vec2 position, in DrawTextOptions options)
    {
        EnsureDrawing();
        ArgumentNullException.ThrowIfNull(text);
        if (text.Length == 0)
            return;

        queue.Enqueue(new RenderCommand2D
        {
            Kind = RenderCommandKind2D.Text,
            Transform = Transform2D.Identity,
            Text = text,
            TextSize = options.Size <= 0.0f ? 14.0f : options.Size,
            FontFamily = string.IsNullOrWhiteSpace(options.FontFamily) ? "Segoe UI" : options.FontFamily,
            FontWeight = options.Weight <= 0 ? 400 : options.Weight,
            FontItalic = options.Italic,
            LineStart = WorldToScreen(position),
            Color = options.Color,
            Clip = CurrentClip,
            Layer = options.Layer
        });
        submittedVertices += text.Length * 4;
        submittedIndices += text.Length * 6;
    }

    public void PushClip(Rect clip)
    {
        EnsureDrawing();
        clipStack.Push(clip);
    }

    public void PopClip()
    {
        EnsureDrawing();
        if (clipStack.Count == 0)
            throw new InvalidOperationException("Renderer2D clip stack is empty.");
        clipStack.Pop();
    }

    public void End()
    {
        EnsureDrawing();
        if (device is null)
            throw new InvalidOperationException("Renderer2D has not been initialized.");

        IReadOnlyList<RenderCommand2D> sorted = queue.DrainSorted();
        IReadOnlyList<Batch2D> batches = BatchBuilder2D.Build(sorted);

        using ICommandList2D commandList = device.CreateCommandList();
        commandList.BeginFrame(beginInfo.ClearColor, beginInfo.ClearTarget);
        foreach (Batch2D batch in batches)
            commandList.SubmitBatch(batch, resources);
        commandList.EndFrame();
        device.Present();

        stats = new Renderer2DStats
        {
            SubmittedImages = sorted.Count(c => c.Kind == RenderCommandKind2D.Image),
            SubmittedSprites = sorted.Count(c => c.Kind == RenderCommandKind2D.Sprite),
            SubmittedPolygons = sorted.Count(c => c.Kind is RenderCommandKind2D.PolygonFill or RenderCommandKind2D.PolygonOutline),
            SubmittedLines = sorted.Count(c => c.Kind == RenderCommandKind2D.Line),
            SubmittedText = sorted.Count(c => c.Kind == RenderCommandKind2D.Text),
            DrawCalls = batches.Count,
            Batches = batches.Count
        };

        isDrawing = false;
    }

    public Renderer2DStats GetStats() => stats;

    public void Dispose()
    {
        device?.Dispose();
    }

    private Rect? CurrentClip => clipStack.Count > 0 ? clipStack.Peek() : null;

    private void RegisterCamera(Camera2D camera)
    {
        if (!camera.Handle.IsValid)
            camera.Handle = new Camera2DHandle(nextCameraId++);

        cameras[camera.Handle] = camera;
    }

    private Transform2D ApplyCamera(in Transform2D transform)
    {
        return new Transform2D(
            WorldToScreen(transform.pos),
            transform.rot - currentCamera.RotationRadians,
            transform.scale * currentCamera.Zoom);
    }

    private Vec2 WorldToScreen(Vec2 world)
    {
        Vec2 viewSize = currentCamera.ViewSize.LengthSquared == 0.0f ? beginInfo.ViewSize : currentCamera.ViewSize;
        Vec2 centered = (world - currentCamera.Position) * currentCamera.Zoom;

        if (currentCamera.RotationRadians != 0.0f)
        {
            float cos = MathF.Cos(-currentCamera.RotationRadians);
            float sin = MathF.Sin(-currentCamera.RotationRadians);
            centered = new Vec2(
                (centered.x * cos) - (centered.y * sin),
                (centered.x * sin) + (centered.y * cos));
        }

        return centered + (viewSize * 0.5f);
    }

    private void EnsureDrawing()
    {
        if (!isDrawing)
            throw new InvalidOperationException("Renderer2D draw calls require Begin before End.");
    }
}
