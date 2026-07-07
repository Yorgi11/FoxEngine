using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Collision;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Contracts.Input;
using FoxEngine.Contracts.Modules;
using FoxEngine.Contracts.Runtime;
using FoxEngine.Contracts.Windowing;
using FoxEngine.Collision;
using FoxEngine.Input;
using FoxEngine.UI;

namespace FoxEngine.Runtime;

internal sealed class FallbackWindowingModule : EngineModuleBase
{
    private readonly FallbackWindowSystem windowSystem = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.windowing.fallback"),
        Name = "FoxEngine Fallback Windowing",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Windowing,
                ContractType = typeof(IWindowSystem),
                Name = "Fallback Windowing"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IWindowSystem>(Capabilities.Windowing, windowSystem);
    }
}

internal sealed class FallbackInputModule : EngineModuleBase, IUpdateSystem
{
    private readonly FallbackInputSystem inputSystem = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.input.fallback"),
        Name = "FoxEngine Fallback Input",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Input,
                ContractType = typeof(IInputSystem),
                Name = "Fallback Input"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IInputSystem>(Capabilities.Input, inputSystem);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        FoxEngine.Input.Input.Bind(inputSystem);
        return ValueTask.CompletedTask;
    }

    public void Update(in EngineTime time)
    {
        inputSystem.BeginFrame(time);
    }
}

internal sealed class FallbackRenderer2DModule : EngineModuleBase
{
    private readonly FallbackRenderer2D renderer = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.renderer2D.fallback"),
        Name = "FoxEngine Fallback Renderer2D",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Renderer2D,
                ContractType = typeof(IRenderer2D),
                Name = "Fallback Renderer2D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IRenderer2D>(Capabilities.Renderer2D, renderer);
    }
}

internal sealed class FallbackCollision2DModule : EngineModuleBase
{
    private readonly FallbackCollision2D collision = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.collision2D.fallback"),
        Name = "FoxEngine Fallback Collision2D",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Collision2D,
                ContractType = typeof(ICollision2D),
                Name = "Fallback Collision2D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<ICollision2D>(Capabilities.Collision2D, collision);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        Collision2D.Bind(collision);
        return ValueTask.CompletedTask;
    }
}

internal sealed class FallbackRenderer3DModule : EngineModuleBase
{
    private readonly FallbackRenderer3D renderer = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.renderer3D.fallback"),
        Name = "FoxEngine Fallback Renderer3D",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Renderer3D,
                ContractType = typeof(IRenderer3D),
                Name = "Fallback Renderer3D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IRenderer3D>(Capabilities.Renderer3D, renderer);
    }
}

internal sealed class FallbackCollision3DModule : EngineModuleBase
{
    private readonly FallbackCollision3D collision = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.collision3D.fallback"),
        Name = "FoxEngine Fallback Collision3D",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Collision3D,
                ContractType = typeof(ICollision3D),
                Name = "Fallback Collision3D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<ICollision3D>(Capabilities.Collision3D, collision);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        Collision3D.Bind(collision);
        return ValueTask.CompletedTask;
    }
}

internal sealed class FallbackUiDrawBackendModule : EngineModuleBase
{
    private readonly FallbackUiDrawBackend backend = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.ui.drawBackend.fallback"),
        Name = "FoxEngine Fallback UI Draw Backend",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.UiDrawBackend,
                ContractType = typeof(IUiDrawBackend),
                Name = "Fallback UI Draw Backend"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IUiDrawBackend>(Capabilities.UiDrawBackend, backend);
    }
}

internal sealed class FallbackUiModule : EngineModuleBase
{
    private readonly UiSystem ui = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.ui.fallback"),
        Name = "FoxEngine Fallback UI",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Ui,
                ContractType = typeof(IUiSystem),
                Name = "Fallback UI"
            }
        ],
        Requires =
        [
            new CapabilityRequirement
            {
                CapabilityId = Capabilities.UiDrawBackend,
                ContractType = typeof(IUiDrawBackend),
                Kind = RequirementKind.Required
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IUiSystem>(Capabilities.Ui, ui);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        ui.BindBackend(context.Capabilities.GetRequired<IUiDrawBackend>(Capabilities.UiDrawBackend));
        if (context.Capabilities.TryGet<IInputSystem>(Capabilities.Input, out IInputSystem? input))
            ui.BindInput(input);
        Ui.Bind(ui);
        return ValueTask.CompletedTask;
    }
}

internal sealed class FallbackWindowSystem : IWindowSystem
{
    private WindowHandle mainWindow = new(1);
    private WindowState state = new()
    {
        Width = 1280,
        Height = 720,
        Mode = WindowMode.Windowed,
        IsFocused = false,
        IsMinimized = false
    };

    public CapabilityId CapabilityId => Capabilities.Windowing;
    public WindowHandle MainWindow => mainWindow;
    public bool IsCloseRequested { get; private set; }
    public WindowState State => state;

    public event Action<WindowResizeEvent>? Resized;
    public event Action<WindowCloseEvent>? CloseRequested;

    public WindowHandle CreateWindow(in WindowDescriptor descriptor)
    {
        mainWindow = new WindowHandle(1);
        state = state with
        {
            Width = descriptor.Width,
            Height = descriptor.Height,
            Mode = descriptor.Mode
        };
        return mainWindow;
    }

    public void SetResolution(WindowHandle window, int width, int height)
    {
        state = state with { Width = width, Height = height };
        Resized?.Invoke(new WindowResizeEvent { Window = window, Width = width, Height = height });
    }

    public void SetMode(WindowHandle window, WindowMode mode)
    {
        state = state with { Mode = mode };
    }

    public NativeWindowHandle GetNativeHandle(WindowHandle window) => default;

    public GraphicsSurfaceHandle CreateGraphicsSurface(WindowHandle window) => default;

    public void PollEvents()
    {
    }

    internal void RequestClose()
    {
        IsCloseRequested = true;
        CloseRequested?.Invoke(new WindowCloseEvent { Window = mainWindow });
    }
}

internal sealed class FallbackInputSystem : IInputSystem
{
    public CapabilityId CapabilityId => Capabilities.Input;
    public InputFrame CurrentFrame { get; private set; }
    public Vec2 MousePosition => Vec2.Zero;
    public Vec2 MouseDelta => Vec2.Zero;
    public float MouseWheelDelta => 0.0f;

    public void BeginFrame(EngineTime time)
    {
        CurrentFrame = new InputFrame
        {
            FrameIndex = time.FrameIndex,
            TimestampSeconds = time.TotalSeconds
        };
    }

    public bool WasPressed(InputActionId action) => false;
    public bool IsHeld(InputActionId action) => false;
    public bool WasReleased(InputActionId action) => false;
    public float GetAxis(InputActionId action) => 0.0f;
    public Vec2 GetAxis2D(InputActionId action) => Vec2.Zero;
    public bool WasMousePressed(MouseButton button) => false;
    public bool IsMouseHeld(MouseButton button) => false;
    public bool WasMouseReleased(MouseButton button) => false;
    public bool WasControllerPressed(int controllerIndex, ControllerButton button) => false;
    public bool IsControllerHeld(int controllerIndex, ControllerButton button) => false;
    public bool WasControllerReleased(int controllerIndex, ControllerButton button) => false;
    public float GetControllerAxis(int controllerIndex, ControllerAxis axis) => 0.0f;
}

internal sealed class FallbackRenderer2D : IRenderer2D
{
    private uint nextImage = 1;
    private uint nextSprite = 1;
    private uint nextPolygon = 1;
    private uint nextCamera = 2;
    private Camera2D camera = Camera2D.Main;
    private Renderer2DStats stats = new()
    {
        SubmittedImages = 0,
        SubmittedSprites = 0,
        SubmittedPolygons = 0,
        DrawCalls = 0,
        Batches = 0
    };

    public CapabilityId CapabilityId => Capabilities.Renderer2D;

    public ImageHandle CreateImage(int width, int height, ReadOnlySpan<byte> rgbaPixels)
    {
        return new ImageHandle(nextImage++);
    }

    public SpriteHandle CreateSprite(ImageHandle image, Rect sourceRect, Vec2 pivot, float pixelsPerUnit = 1.0f)
    {
        return new SpriteHandle(nextSprite++);
    }

    public PolygonHandle CreatePolygon(IReadOnlyList<Vec2> points)
    {
        return new PolygonHandle(nextPolygon++);
    }

    public PolygonHandle CreatePolygon(RenderPolygon2D polygon)
    {
        return CreatePolygon(polygon.Points);
    }

    public Camera2D CreateCamera(Vec2 position, Vec2 viewSize, float zoom = 1.0f)
    {
        Camera2D created = Camera2D.Create(position, viewSize, zoom);
        created.Handle = new Camera2DHandle(nextCamera++);
        return created;
    }

    public void SetCamera(Camera2D camera)
    {
        this.camera = camera;
    }

    public void Begin(in Render2DBeginInfo beginInfo)
    {
        stats = new Renderer2DStats
        {
            SubmittedImages = 0,
            SubmittedSprites = 0,
            SubmittedPolygons = 0,
            DrawCalls = 0,
            Batches = 0
        };
    }

    public void DrawImage(ImageHandle image, in Transform2D transform, in DrawImageOptions options)
    {
        stats = stats with { SubmittedImages = stats.SubmittedImages + 1 };
    }

    public void DrawSprite(SpriteHandle sprite, in Transform2D transform, in DrawSpriteOptions options)
    {
        stats = stats with { SubmittedSprites = stats.SubmittedSprites + 1 };
    }

    public void DrawPolygon(PolygonHandle polygon, in Transform2D transform, in DrawPolygonOptions options)
    {
        stats = stats with { SubmittedPolygons = stats.SubmittedPolygons + 1 };
    }

    public void DrawPolygon(RenderPolygon2D polygon, in Transform2D transform, in DrawPolygonOptions options)
    {
        stats = stats with { SubmittedPolygons = stats.SubmittedPolygons + 1 };
    }

    public void DrawLine(Vec2 start, Vec2 end, in DrawLineOptions options)
    {
        stats = stats with { SubmittedLines = stats.SubmittedLines + 1 };
    }

    public void DrawText(string text, Vec2 position, in DrawTextOptions options)
    {
        stats = stats with { SubmittedText = stats.SubmittedText + 1 };
    }

    public void PushClip(Rect clip)
    {
    }

    public void PopClip()
    {
    }

    public void End()
    {
    }

    public Renderer2DStats GetStats() => stats;
}

internal sealed class FallbackUiDrawBackend : IUiDrawBackend
{
    public CapabilityId CapabilityId => Capabilities.UiDrawBackend;
    public void BeginUi(in UiDrawBeginInfo beginInfo) { }
    public void DrawText(in UiTextDrawCommand command) { }
    public void DrawRectangle(in UiRectDrawCommand command) { }
    public void DrawCircle(in UiCircleDrawCommand command) { }
    public void DrawPolygon(in UiPolygonDrawCommand command) { }
    public void DrawTexture(in UiTextureDrawCommand command) { }
    public void PushClip(Rect clip) { }
    public void PopClip() { }
    public void EndUi() { }
}

internal sealed class FallbackRenderer3D : IRenderer3D
{
    private uint nextMesh = 1;
    private uint nextTexture = 1;
    private uint nextShader = 1;
    private uint nextMaterial = 1;
    private uint nextCamera = 1;
    private int submitted;
    private Renderer3DStats stats;

    public CapabilityId CapabilityId => Capabilities.Renderer3D;
    public Camera3DHandle CreatePerspectiveCamera(Vec3 position, Quat rotation, float verticalFovDegrees, float aspectRatio, float nearPlane, float farPlane) => new(nextCamera++);
    public void SetCameraTransform(Camera3DHandle camera, in Transform3D transform) { }
    public void SetCameraPerspective(Camera3DHandle camera, float verticalFovDegrees, float aspectRatio, float nearPlane, float farPlane) { }
    public MeshHandle CreateMesh(ReadOnlySpan<Vertex3D> vertices, ReadOnlySpan<uint> indices) => new(nextMesh++);
    public MeshHandle CreateCubeMesh() => new(nextMesh++);
    public MeshHandle CreatePlaneMesh() => new(nextMesh++);
    public TextureHandle CreateTexture2D(int width, int height, ReadOnlySpan<byte> rgba32Data) => new(nextTexture++);
    public TextureHandle CreateCheckerTexture(int width = 64, int height = 64, int cellSize = 8) => new(nextTexture++);
    public ShaderHandle CreateShader(string name, string hlslSource) => new(nextShader++);
    public MaterialHandle CreateMaterial(ShaderHandle shader, Color baseColor, TextureHandle mainTexture) => new(nextMaterial++);
    public void SetMaterialColor(MaterialHandle material, Color color) { }
    public void SetMaterialTexture(MaterialHandle material, TextureHandle texture) { }
    public void Begin(in Render3DBeginInfo beginInfo) { submitted = 0; stats = default; }
    public void DrawMesh(MeshHandle mesh, MaterialHandle material, in Transform3D transform, in DrawMeshOptions options) { submitted++; }
    public void End()
    {
        stats = new Renderer3DStats
        {
            SubmittedMeshes = submitted,
            VisibleMeshes = submitted,
            CulledMeshes = 0,
            DrawCalls = submitted,
            Batches = submitted,
            MaterialSwitches = submitted,
            ShaderSwitches = submitted
        };
    }
    public Renderer3DStats GetStats() => stats;
}

internal sealed class FallbackCollision2D : ICollision2D
{
    private readonly Collision2DSystem collision = new();

    public CapabilityId CapabilityId => Capabilities.Collision2D;
    public IReadOnlyList<Collider2D> Colliders => collision.Colliders;
    public Collider2D AddCollider(Collider2D collider) => collision.AddCollider(collider);
    public Collider2D AddBox(Vec2 center, Vec2 size, CollisionLayer layer = CollisionLayer.layer1) => collision.AddBox(center, size, layer);
    public Collider2D AddCircle(Vec2 center, float radius, CollisionLayer layer = CollisionLayer.layer1) => collision.AddCircle(center, radius, layer);
    public Collider2D AddPolygon(Vec2 position, IReadOnlyList<Vec2> points, CollisionLayer layer = CollisionLayer.layer1) => collision.AddPolygon(position, points, layer);
    public bool RemoveCollider(Collider2D collider) => collision.RemoveCollider(collider);
    public void ClearColliders() => collision.ClearColliders();
    public void SetLayersCollide(CollisionLayer a, CollisionLayer b, bool shouldCollide) => collision.SetLayersCollide(a, b, shouldCollide);
    public bool GetLayersCollide(CollisionLayer a, CollisionLayer b) => collision.GetLayersCollide(a, b);
    public bool Overlaps(Collider2D a, Collider2D b) => collision.Overlaps(a, b);
    public IReadOnlyList<Collider2D> OverlapCollider(Collider2D collider) => collision.OverlapCollider(collider);
    public RaycastHit2D Raycast(Vec2 start, Vec2 end, params int[] layers) => collision.Raycast(start, end, layers);
    public RaycastHit2D[] RaycastAll(Vec2 start, Vec2 end, params int[] layers) => collision.RaycastAll(start, end, layers);
}

internal sealed class FallbackCollision3D : ICollision3D
{
    private readonly Collision3DSystem collision = new();

    public CapabilityId CapabilityId => Capabilities.Collision3D;
    public IReadOnlyList<Collider3D> Colliders => collision.Colliders;
    public Collider3D AddCollider(Collider3D collider) => collision.AddCollider(collider);
    public Collider3D AddBox(Vec3 center, Vec3 size, CollisionLayer layer = CollisionLayer.layer1) => collision.AddBox(center, size, layer);
    public Collider3D AddSphere(Vec3 center, float radius, CollisionLayer layer = CollisionLayer.layer1) => collision.AddSphere(center, radius, layer);
    public Collider3D AddCapsule(Vec3 center, float radius, float height, CollisionLayer layer = CollisionLayer.layer1) => collision.AddCapsule(center, radius, height, layer);
    public Collider3D AddMesh(Vec3 position, IReadOnlyList<Vec3> vertices, IReadOnlyList<int> indices, CollisionLayer layer = CollisionLayer.layer1) => collision.AddMesh(position, vertices, indices, layer);
    public bool RemoveCollider(Collider3D collider) => collision.RemoveCollider(collider);
    public void ClearColliders() => collision.ClearColliders();
    public void SetLayersCollide(CollisionLayer a, CollisionLayer b, bool shouldCollide) => collision.SetLayersCollide(a, b, shouldCollide);
    public bool GetLayersCollide(CollisionLayer a, CollisionLayer b) => collision.GetLayersCollide(a, b);
    public bool Overlaps(Collider3D a, Collider3D b) => collision.Overlaps(a, b);
    public IReadOnlyList<Collider3D> OverlapCollider(Collider3D collider) => collision.OverlapCollider(collider);
    public RaycastHit3D Raycast(Vec3 start, Vec3 end, params int[] layers) => collision.Raycast(start, end, layers);
    public RaycastHit3D[] RaycastAll(Vec3 start, Vec3 end, params int[] layers) => collision.RaycastAll(start, end, layers);
}
