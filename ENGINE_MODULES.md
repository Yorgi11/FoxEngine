# FoxEngine Module Usage

This document describes the engine modules and runtime contracts currently present in this repository. The implemented built-in modules are:

- `WindowingModule` in `FoxEngine.Windowing`
- `InputModule` in `FoxEngine.Input`
- `Renderer2DModule` in `FoxEngine.Renderer2D`
- `Renderer3DModule` in `FoxEngine.Renderer3D`
- `Collision2DModule` in `FoxEngine.Collision`
- `Collision3DModule` in `FoxEngine.Collision`
- `Physics3DModule` in `FoxEngine.Physics3D`
- `UiModule` in `FoxEngine.UI`
- `UiRenderer2DAdapterModule` in `FoxEngine.UI.Renderer2D`

The runtime also exposes capability, module, game lifecycle, resource, timing, math, and type contracts used by those modules. Capability IDs for future systems such as ECS, particles, networking, and servers exist in `Capabilities`, but those modules are not implemented in this tree yet.

## Quick Start

Use the CLI to create a project that references this engine:

```powershell
fxe new MyGame
cd MyGame
fxe run test
fxe build
```

The generated project contains:

- `fxe.project.json`, which records the project name, engine project path, and build folder.
- `Main.cs`, which creates a `ScriptHost`, configures the window module, and calls `FoxEngineApp.Run`.
- `Game.cs`, which derives from `FoxGame` and implements game callbacks.

The CLI commands currently available are:

```text
fxe new ProjectName [optionalProjectFolder]
fxe doctor
fxe shell-init powershell
fxe run test [seconds]
fxe run build [optionalSaveFolder]
fxe build [optionalSaveFolder]
```

`fxe run test [seconds]` publishes a Debug build into a temporary sandbox, runs it with `--fxe-test`, and deletes the sandbox afterward. `fxe build [optionalSaveFolder]` publishes a Release build to the manifest `BuildFolder` or to the supplied folder.

## Runtime Entry Points

The simplest entry point is `FoxEngineApp.Run`:

```csharp
using FoxEngine.Runtime;

public static int Main(string[] args)
{
    return FoxEngineApp.Run<Game>(args);
}
```

`FoxEngineApp.Run` creates the default module set, fills missing modules with fallback implementations, builds the engine, and runs it.

To customize built-in modules, pass a module configuration callback:

```csharp
using FoxEngine.Contracts.Windowing;
using FoxEngine.Runtime;
using FoxEngine.Windowing;

return FoxEngineApp.Run(
    new Game(),
    args,
    modules =>
    {
        modules.Windowing = new WindowingModule(new WindowDescriptor
        {
            Title = "My Game",
            Width = 1280,
            Height = 720,
            Mode = WindowMode.Windowed,
            Resizable = true,
            Visible = true
        });
    });
```

For lower-level control, build an engine directly:

```csharp
using FoxEngine.Input;
using FoxEngine.Renderer2D;
using FoxEngine.Renderer3D;
using FoxEngine.Runtime;
using FoxEngine.UI;
using FoxEngine.UI.Renderer2D;
using FoxEngine.Windowing;

using Engine engine = Engine.CreateBuilder(args)
    .AddModule(new WindowingModule())
    .AddModule(new InputModule())
    .AddModule(new Renderer2DModule())
    .AddModule(new Renderer3DModule())
    .AddModule(new Collision2DModule())
    .AddModule(new Collision3DModule())
    .AddModule(new UiRenderer2DAdapterModule())
    .AddModule(new UiModule())
    .AddGame(new Game())
    .Build();

return engine.Run(new EngineRunOptions
{
    RunUntilStopRequested = true,
    TargetFramesPerSecond = 60
});
```

When using `Engine` directly, the core loop invokes `OnUpdate` and `OnFixedUpdate`. If you want `FoxGame.OnRender` to be called, use a host game like the CLI template does, or call your render routine from `OnUpdate`.

## Game Lifecycle

Games derive from `FoxGame`. Override only the callbacks you need:

```csharp
using FoxEngine.Contracts.Graphics;
using FoxEngine.Runtime;

public sealed class Game : FoxGame
{
    public override void OnExist() { }
    public override void OnEnable() { }
    public override void OnFirstUpdate() { }
    public override void OnUpdate() { }
    public override void OnFixedUpdate() { }
    public override void OnRender(IRenderer2D renderer) { }
    public override void OnDisable() { }
    public override void OnDestroy() { }
}
```

The runtime order is:

1. `OnExist`
2. Module `ConfigureAsync`, `InitializeAsync`, and `StartAsync`
3. `OnEnable`
4. First frame: `OnFirstUpdate`
5. Each frame: module updates, `OnUpdate`, and zero or more `OnFixedUpdate` calls
6. Shutdown: `OnDisable`, module `StopAsync`, `OnDestroy`, and module disposal

Use `Context.RequestStop()` to stop the run loop from game code.

The `GameContext` provides:

- `Context.Capabilities` for resolving module capabilities.
- `Context.Logger` for logging.
- `Context.Clock` for timing data.
- `Context.Resources` for runtime resource registration.
- `Context.IsHeadless` to detect headless builds.
- `Context.StopRequested` to check whether shutdown has been requested.

## Module System

Modules implement `IEngineModule` or derive from `EngineModuleBase`.

```csharp
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Modules;

public sealed class MyModule : EngineModuleBase
{
    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("my.module"),
        Name = "My Module"
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
    }
}
```

Module descriptors declare:

- `Provides`: capabilities registered by the module.
- `Requires`: required capabilities that must be available.
- `Optional`: optional capabilities the module can use when present.
- `ConflictsWith`: module IDs that cannot be loaded at the same time.

`EngineBuilder` validates module descriptors by default. You can change build behavior with `EngineBuildOptions`:

```csharp
using FoxEngine.Runtime;

EngineBuildOptions options = new()
{
    IsHeadless = false,
    ValidateModulesOnBuild = true,
    ThrowOnValidationFailure = true,
    FixedDeltaSeconds = 1.0f / 60.0f,
    MaxFixedStepsPerFrame = 5
};
```

## Capabilities

Modules communicate through capability contracts instead of concrete module types. Resolve capabilities through `Context.Capabilities`:

```csharp
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;

IRenderer2D renderer = Context.Capabilities.GetRequired<IRenderer2D>(Capabilities.Renderer2D);
```

Use `TryGet` when a capability is optional:

```csharp
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Windowing;

if (Context.Capabilities.TryGet(Capabilities.Windowing, out IWindowSystem? windowing))
{
    WindowState state = windowing.State;
}
```

## Windowing Module

`WindowingModule` provides `IWindowSystem` as `Capabilities.Windowing`.

Default descriptor:

```csharp
new WindowDescriptor
{
    Title = "FoxEngine",
    Width = 1280,
    Height = 720,
    Mode = WindowMode.Windowed,
    Resizable = true,
    Visible = true
}
```

Create a custom window:

```csharp
modules.Windowing = new WindowingModule(new WindowDescriptor
{
    Title = "Editor",
    Width = 1600,
    Height = 900,
    Mode = WindowMode.Windowed,
    Resizable = true,
    Visible = true
});
```

Use the capability from game or module code:

```csharp
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Windowing;

IWindowSystem windowing = Context.Capabilities.GetRequired<IWindowSystem>(Capabilities.Windowing);
windowing.SetResolution(windowing.MainWindow, 1024, 768);
windowing.Resized += resize => { /* respond to resize */ };
```

The module polls window events during module update. When the main window requests close, the engine requests shutdown.

## Input Module

`InputModule` requires `Capabilities.Windowing` and provides `IInputSystem` as `Capabilities.Input`.

During initialization, the module binds the static generated input facade:

```csharp
using FInput = FoxEngine.Input.Input;
```

The currently generated actions are:

- `FInput.iaction.move`: 2D axis mapped to `A`, `D`, `S`, `W`
- `FInput.iaction.fire`: button mapped to left mouse button and `Space`

Use input in `OnUpdate`:

```csharp
using FInput = FoxEngine.Input.Input;
using FoxEngine.Types;

public override void OnUpdate()
{
    Vec2 movement = FInput.GetAxis2D(FInput.iaction.move);

    if (FInput.WasPressed(FInput.iaction.fire))
    {
        // Fire once on the press frame.
    }
}
```

The input system also exposes mouse state:

```csharp
Vec2 mousePosition = FInput.MousePosition;
Vec2 mouseDelta = FInput.MouseDelta;
float wheel = FInput.MouseWheelDelta;
```

Controller methods are present on `IInputSystem`, but currently return neutral values.

## Renderer2D Module

`Renderer2DModule` requires `Capabilities.Windowing` and provides `IRenderer2D` as `Capabilities.Renderer2D`.

The current backend is GDI-based and initializes from the main native window handle. Rendering starts with `Begin`, submits draw calls, and finishes with `End`.

The core engine does not automatically call `FoxGame.OnRender`. The generated project template uses a `ScriptHost` that calls script `OnRender` methods during its `OnUpdate` method. If you build the engine manually with your game as the root game, start and end rendering from your own `OnUpdate` or from a custom host.

Basic render flow inside a host-rendered `OnRender` callback:

```csharp
using FoxEngine.Contracts.Graphics;
using FoxEngine.Types;

public override void OnRender(IRenderer2D renderer)
{
    renderer.Begin(new Render2DBeginInfo
    {
        ViewSize = new Vec2(1280, 720),
        ClearColor = Color.Black,
        ClearTarget = true
    });

    // Draw calls go here.

    renderer.End();
}
```

If you do not use a host, resolve the renderer and perform the same `Begin`/draw/`End` sequence from `OnUpdate`.

### Drawing Polygons

Create reusable polygon handles, then draw them with a transform and options:

```csharp
using FoxEngine.Contracts.Graphics;
using FoxEngine.Types;

private PolygonHandle square;

public override void OnRender(IRenderer2D renderer)
{
    if (!square.IsValid)
        square = renderer.CreatePolygon(Polygon2D.SquarePolygon(32.0f));

    renderer.DrawPolygon(
        square,
        new Transform2D(new Vec2(100.0f, 100.0f), 0.0f, Vec2.One),
        new DrawPolygonOptions
        {
            FillColor = Color.Red,
            OutlineColor = Color.White,
            OutlineThickness = 2.0f,
            FillMode = PolygonFillMode.FillAndOutline,
            Layer = 0
        });
}
```

`Polygon2D` includes helpers for square, rectangle, and circle point lists.

### Drawing Images And Sprites

Create an image from RGBA pixels, optionally create a sprite from a source rectangle, then draw it:

```csharp
using FoxEngine.Contracts.Graphics;
using FoxEngine.Types;

ImageHandle image = renderer.CreateImage(width, height, rgbaPixels);
SpriteHandle sprite = renderer.CreateSprite(
    image,
    new Rect(0.0f, 0.0f, width, height),
    pivot: new Vec2(0.5f, 0.5f),
    pixelsPerUnit: 1.0f);

renderer.DrawSprite(
    sprite,
    new Transform2D(Vec2.Zero, 0.0f, Vec2.One),
    new DrawSpriteOptions
    {
        Tint = Color.White,
        Layer = 0,
        FlipX = false,
        FlipY = false
    });
```

Use `DrawImageOptions` for raw image drawing:

```csharp
renderer.DrawImage(
    image,
    new Transform2D(Vec2.Zero, 0.0f, Vec2.One),
    new DrawImageOptions
    {
        Tint = Color.White,
        Layer = 0
    });
```

Renderer stats are available with `renderer.GetStats()`.

## Renderer3D Module

`Renderer3DModule` requires `Capabilities.Windowing` and provides `IRenderer3D` as `Capabilities.Renderer3D`.

The current backend is a Windows/GDI software rasterizer. It uses the native window handle directly, maintains a color buffer and depth buffer, rasterizes indexed triangle meshes on the CPU, and presents the frame with `StretchDIBits`. Public APIs remain backend-neutral.

The generated project template creates:

- A perspective camera.
- A cube mesh.
- A procedural checker texture.
- A textured material and a material-colored mesh.
- Two overlapping rotating cubes, rendered depth-correctly.
- Periodic Renderer3D stats logging.

Basic flow:

```csharp
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Runtime;
using FoxEngine.Types;

private IRenderer3D renderer3D = null!;
private Camera3DHandle camera;
private MeshHandle cube;
private MaterialHandle material;

public override void OnFirstUpdate()
{
    renderer3D = Context.Capabilities.GetRequired<IRenderer3D>(Capabilities.Renderer3D);
    camera = renderer3D.CreatePerspectiveCamera(
        new Vec3(0, 0, -6),
        Quat.Identity,
        60.0f,
        1280.0f / 720.0f,
        0.1f,
        100.0f);

    cube = renderer3D.CreateCubeMesh();
    TextureHandle checker = renderer3D.CreateCheckerTexture();
    ShaderHandle shader = renderer3D.CreateShader("Sample/Unlit", "float4 PSMain() : SV_TARGET { return 1; }");
    material = renderer3D.CreateMaterial(shader, Color.White, checker);
}

public override void OnRender3D(IRenderer3D renderer)
{
    renderer.Begin(new Render3DBeginInfo
    {
        Camera = camera,
        ViewSize = new Vec2(1280, 720),
        ClearColor = Color.Black,
        ClearTarget = true,
        ClearDepth = true
    });

    renderer.DrawMesh(
        cube,
        material,
        new Transform3D(Vec3.Zero, Quat.Identity, Vec3.One),
        new DrawMeshOptions { DepthMode = DepthMode.ReadWrite, CullMode = CullMode.Back });

    renderer.End();
}
```

`Renderer3DStats` exposes submitted mesh count, visible/culled count, draw calls, batches, material switches, shader switches, and submitted vertex/index counts.

Built-in HLSL source strings for `MeshUnlit` and `MeshLit` are included as renderer resources. The software backend stores shader handles and material shader links, but does not compile or execute HLSL bytecode yet.

## Physics3D Module

`Physics3DModule` provides `IPhysics3D` as `Capabilities.Physics3D`, binds the static `Physics3D` facade, and advances `Physics3D.DefaultWorld` with fixed steps during module updates. The public API uses FXE-owned `Vec3`, `Quat`, `Transform3D`, `PhysicsWorld3D`, `PhysicsBody3D`, and `PhysicsShape3D` types.

The default backend is Box3D v0.1.0. It supports the first rigid-body slice: manual worlds, an engine-owned default world, static/kinematic/dynamic bodies, box/sphere/capsule/mesh/heightfield shapes, reusable `PhysicsMesh3D` and `PhysicsHeightField3D` resources, all Box3D joint creation families, debug draw callbacks, worker-count control, recording capture/save/load, large-world build detection, fixed stepping, transform and velocity access, transform bindings, deterministic cleanup, copied body movement events, contact begin/end events, contact hit events, sensor begin/end events, and simulation shape filtering. The native DLL must be built under `native/box3d`; see `docs/physics/Box3DIntegration.md`.

`Collision3D` also uses Box3D for its query broadphase, ray traversal, primitive ray hits, and FXE collision-layer category/mask filtering. `Collider3D` is a descriptor-backed handle: use methods such as `SetPosition`, `SetSphere`, `SetBox`, `SetCapsule`, `SetMesh`, `SetLayer`, and `SetEnabled` to update it. Those calls mark only the changed collider dirty and keep persistent native bodies/shapes synchronized. Mesh colliders still use managed triangle ray refinement after Box3D broadphase filtering.

Basic usage:

```csharp
using FoxEngine.Physics3D;

using PhysicsWorld3D world = Physics3D.CreateWorld(PhysicsWorld3DConfig.Default);
PhysicsBody3D body = world.CreateBody(new PhysicsBody3DDesc
{
    Type = PhysicsBodyType3D.Dynamic,
    Transform = new Transform3D(new Vec3(0, 5, 0))
});

body.AddBox(new BoxShape3DDesc
{
    HalfExtents = new Vec3(0.5f, 0.5f, 0.5f),
    Density = 1.0f,
    Material = PhysicsMaterial3D.Default
});

world.FixedStep();
```

For engine-driven gameplay code, use the default world and bind body transforms:

```csharp
Transform3D actorTransform = new(new Vec3(0, 5, 0));
PhysicsBody3D actorBody = Physics3D.DefaultWorld.CreateBody(new PhysicsBody3DDesc
{
    Type = PhysicsBodyType3D.Dynamic,
    Transform = actorTransform
});

actorBody.AddBox(new BoxShape3DDesc
{
    HalfExtents = new Vec3(0.5f, 0.5f, 0.5f),
    Density = 1.0f,
    Material = PhysicsMaterial3D.Default
});

using Physics3DTransformBinding binding =
    Physics3D.BindBodyToTransform(actorBody, value => actorTransform = value);
```

Static level meshes can be shared across shapes:

```csharp
using PhysicsMesh3D floorMesh = Physics3D.CreateMesh(new PhysicsMesh3DDesc
{
    Vertices = [a, b, c, d],
    Indices = [0, 2, 1, 0, 3, 2],
    IdentifyEdges = true,
    WeldVertices = true
});

PhysicsBody3D floor = Physics3D.DefaultWorld.CreateBody(new PhysicsBody3DDesc
{
    Type = PhysicsBodyType3D.Static,
    Transform = Transform3D.Identity
});

floor.AddMesh(new MeshShape3DDesc
{
    Mesh = floorMesh,
    Scale = Vec3.One,
    Material = PhysicsMaterial3D.Default
});
```

Heightfields are available for terrain grids:

```csharp
using PhysicsHeightField3D terrain = Physics3D.CreateHeightField(new PhysicsHeightField3DDesc
{
    CountX = 128,
    CountZ = 128,
    Scale = new Vec3(1.0f, 1.0f, 1.0f),
    Heights = terrainHeights,
    MaterialIndices = terrainMaterials
});

PhysicsBody3D terrainBody = Physics3D.DefaultWorld.CreateBody(new PhysicsBody3DDesc
{
    Type = PhysicsBodyType3D.Static,
    Transform = Transform3D.Identity
});

terrainBody.AddHeightField(new HeightFieldShape3DDesc
{
    HeightField = terrain,
    Material = PhysicsMaterial3D.Default
});
```

Box3D joints expose managed creation descriptors. The joint frame x/y/z axes follow Box3D's native joint conventions:

```csharp
PhysicsJoint3D rope = Physics3D.DefaultWorld.CreateDistanceJoint(new DistanceJoint3DDesc
{
    Base = new PhysicsJoint3DBaseDesc
    {
        BodyA = anchor,
        BodyB = actor,
        LocalFrameA = Transform3D.Identity,
        LocalFrameB = Transform3D.Identity
    },
    Length = 3.0f,
    EnableLimit = true,
    MinLength = 1.0f,
    MaxLength = 3.0f
});

PhysicsJoint3D slider = Physics3D.DefaultWorld.CreatePrismaticJoint(new PrismaticJoint3DDesc
{
    Base = new PhysicsJoint3DBaseDesc
    {
        BodyA = rail,
        BodyB = platform,
        LocalFrameA = Transform3D.Identity,
        LocalFrameB = Transform3D.Identity
    },
    EnableLimit = true,
    LowerTranslation = -2.0f,
    UpperTranslation = 2.0f,
    EnableMotor = true,
    MaxMotorForce = 100.0f,
    MotorSpeed = 1.0f
});
```

Debug draw is renderer-agnostic: pass callbacks and route them to your own renderer or tooling overlay.

```csharp
Physics3D.DefaultWorld.DebugDraw(new PhysicsDebugDraw3DCallbacks
{
    DrawSegment = (a, b, color) => DrawDebugLine(a, b, color),
    DrawSphere = (center, radius, color, alpha) => DrawDebugSphere(center, radius, color, alpha)
}, PhysicsDebugDraw3DOptions.Default with
{
    DrawShapes = true,
    DrawJoints = true,
    DrawContacts = true
});
```

Advanced Box3D controls are exposed where the native backend supports them directly:

```csharp
PhysicsWorld3D world = Physics3D.CreateWorld(PhysicsWorld3DConfig.Default with
{
    WorkerCount = 1
});

Console.WriteLine($"Large-world build: {Physics3D.IsDoublePrecision}");

using PhysicsRecording3D recording = Physics3D.CreateRecording(1024 * 1024);
world.StartRecording(recording);
world.FixedStep();
world.StopRecording();
recording.Save("physics.b3rec");
```

## Collision Modules

`Collision2DModule` provides `ICollision2D` as `Capabilities.Collision2D`. `Collision3DModule` provides `ICollision3D` as `Capabilities.Collision3D`. The default `FoxEngineApp` module set includes both modules and binds the static facades:

```csharp
using FoxEngine.Collision;
using FoxEngine.Contracts.Collision;
using FoxEngine.Types;

Collider2D wall = Collision2D.AddBox(new Vec2(4, 0), new Vec2(1, 8));
Collider2D trigger = Collision2D.AddPolygon(
    new Vec2(0, 0),
    [new Vec2(-1, -1), new Vec2(1, -1), new Vec2(0, 1)]);

bool touching2D = Collision2D.Overlaps(wall, trigger);
RaycastHit2D hit2D = Collision2D.Raycast(new Vec2(-5, 0), new Vec2(5, 0), (int)CollisionLayer.layer1);
```

2D colliders support boxes, circles, polygons, layer filtering, pair overlap checks, collider overlap queries, and sorted raycast results. Polygon overlap uses separating-axis tests and polygon raycasts test against polygon edges.

3D colliders expose the same lifecycle and query surface for boxes, spheres, capsules, and meshes:

```csharp
using FoxEngine.Collision;
using FoxEngine.Contracts.Collision;
using FoxEngine.Types;

Collider3D box = Collision3D.AddBox(new Vec3(0, 0, 0), new Vec3(2, 2, 2));
Collider3D sphere = Collision3D.AddSphere(new Vec3(1, 0, 0), 0.5f);
Collider3D capsule = Collision3D.AddCapsule(new Vec3(0, 2, 0), 0.4f, 2.0f);
Collider3D mesh = Collision3D.AddMesh(Vec3.Zero, vertices, indices);

sphere.SetPosition(new Vec3(2, 0, 0));
sphere.SetLayer(CollisionLayer.layer2);

bool touching3D = Collision3D.Overlaps(box, sphere);
RaycastHit3D hit3D = Collision3D.Raycast(new Vec3(0, 0, -5), new Vec3(0, 0, 5));
```

`ICollision3D` mirrors the 2D contract with `AddCollider`, `RemoveCollider`, `Clear`, `SetLayersCollide`, `GetLayersCollide`, `Overlaps`, `OverlapCollider`, `Raycast`, and `RaycastAll`.

## UI Module

`UiModule` provides `IUiSystem` as `Capabilities.Ui`. It is renderer-agnostic and requires an `IUiDrawBackend` registered as `Capabilities.UiDrawBackend`.

`UiRenderer2DAdapterModule` is the built-in adapter that requires `IRenderer2D` and provides `IUiDrawBackend`. The UI module submits UI draw commands to the backend; the adapter translates them to Renderer2D image, polygon, and clipping calls.

The default `FoxEngineApp` module set includes the Renderer2D UI adapter and UI module. The generated project template draws a Phase 5 debug panel from `OnRender`, inside the renderer frame managed by the template host.

Basic UI flow:

```csharp
using FoxEngine.Contracts.Graphics;
using FoxEngine.UI;
using FoxEngine.Types;

private int clickedCount;

public override void OnRender(IRenderer2D renderer)
{
    Ui.Begin(new UiBeginInfo
    {
        ViewSize = new Vec2(1280, 720),
        DpiScale = 1.0f
    });

    Ui.BeginPanel("Debug", new Rect(20, 20, 360, 260));
    Ui.Label("FoxEngine UI Test");
    Ui.Label($"Mouse: {Ui.Input.MousePosition.x:0}, {Ui.Input.MousePosition.y:0}");
    Ui.Label($"Delta: {Ui.Input.MouseDelta.x:0}, {Ui.Input.MouseDelta.y:0}");
    Ui.Label($"Wheel: {Ui.Input.MouseWheelDelta:0.00}");

    if (Ui.Button("Click Me"))
        clickedCount++;

    Ui.Label($"Clicked Count: {clickedCount}");
    Ui.Label($"UI Commands: {Ui.Stats.SubmittedCommands}");
    Ui.EndPanel();

    Ui.End();
}
```

Primitive UI commands are also available:

```csharp
Ui.Rectangle(new Rect(420, 20, 96, 48), Color.Blue, 4.0f);
Ui.Circle(new Vec2(560, 44), 24.0f, Color.Red);
Ui.Polygon(points, Color.Green);
Ui.Image(imageHandle, new Rect(620, 20, 64, 64), Color.White);
Ui.PushClip(new Rect(420, 92, 180, 38));
Ui.PopClip();
```

Text rendering is backed by the Renderer2D GDI backend through `IRenderer2D.DrawText`. It supports color, size, layer, font family, weight, italic, grapheme-aware measurement, word wrapping, lightweight rich text markup, and file-backed font registration.

Rich text supports simple nested tags:

```csharp
Ui.RichText(
    "[b]Bold[/] [i]italic[/] [color=#48A7FFFF]colored[/] [size=18]large[/]",
    new Rect(20, 20, 300, 80),
    UiTextStyle.Default);
```

Register a system font family or load a font file:

```csharp
UiFont segoe = Ui.RegisterFontFamily("Segoe UI");
UiFont custom = Ui.LoadFontAsset("Assets/Fonts/MyFont.ttf", "My Font Family");
```

Font asset loading registers the font privately with GDI on Windows. If the internal font family name differs from the file name, pass the family name explicitly.

## Timing And Run Options

`Context.Clock.Time` exposes frame timing. The generated template uses:

```csharp
player.transform.pos += movement * player.speed * Context.Clock.Time.DeltaSeconds;
```

Run options control loop limits and pacing:

```csharp
engine.Run(new EngineRunOptions
{
    RunUntilStopRequested = true,
    MaxFrames = null,
    MaxRunSeconds = null,
    TargetFramesPerSecond = 60
});
```

For tests or smoke runs, cap execution:

```csharp
engine.Run(new EngineRunOptions
{
    RunUntilStopRequested = false,
    MaxRunSeconds = 0.25,
    TargetFramesPerSecond = 60
});
```

Fixed updates use `EngineBuildOptions.FixedDeltaSeconds`, defaulting to `1.0f / 60.0f`.

## Math And Types

The `FoxEngine.Types` namespace contains common value types used across modules:

- `Vec2`, `Vec3`, `Vec4`
- `Mat3`, `Mat4`
- `Quat`
- `Transform2D`, `Transform3D`
- `Rect`
- `Bounds2D`, `Bounds3D`
- `Color`

These are intended for engine-facing transforms, colors, geometry, and rendering APIs.

## Current Limitations

- The built-in input action facade is currently generated as `move` and `fire` only.
- Controller input contract methods exist but return neutral values.
- Renderer2D currently uses the GDI backend.
- Renderer3D currently uses a GDI software rasterizer backend. It is intended as a stable API and sample-rendering bridge until a hardware D3D11 backend is added.
- Renderer3D stores HLSL shader source handles and built-in shader strings, but the current software backend does not compile HLSL bytecode or execute GPU shaders.
- Renderer3D culling and batching are foundations only; frustum culling is conservative and GPU instancing is not implemented yet.
- Collision3D uses Box3D for 3D query broadphase and ray traversal. Mesh raycasts still refine against managed indexed triangles after the Box3D broadphase hit.
- Physics3D copies body movement, contact begin/end, contact hit, and sensor begin/end events after stepping.
- UI shaping is intentionally lightweight: layout avoids splitting grapheme clusters and delegates glyph rendering to GDI, but it does not implement full HarfBuzz-style shaping, bidirectional layout, kerning control, or rich text beyond the built-in simple tags.
- Fallback modules are used by `FoxEngineApp` when default module construction fails or a module slot is left null, but they are intended as safety fallbacks rather than full feature modules.
- Capability IDs for additional systems exist before their concrete modules.
