using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FoxEngine.Cli;

internal static class Program
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static async Task<int> Main(string[] args)
    {
        try
        {
            if (args.Length == 0)
                return Usage();

            return args[0].ToLowerInvariant() switch
            {
                "new" => await NewAsync(args.Skip(1).ToArray()),
                "doctor" => await DoctorAsync(),
                "shell-init" => ShellInit(args.Skip(1).ToArray()),
                "build" => await BuildAsync(args.Skip(1).ToArray()),
                "run" => await RunAsync(args.Skip(1).ToArray()),
                "-h" or "--help" or "help" => Usage(),
                _ => Error($"Unknown command '{args[0]}'.")
            };
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"fxe: {exception.Message}");
            return 1;
        }
    }

    private static Task<int> NewAsync(string[] args)
    {
        if (args.Length is < 1 or > 2)
            return Task.FromResult(Error("Usage: fxe new ProjectName [optionalProjectFolder]"));

        string projectName = args[0];
        if (!IsValidProjectName(projectName))
            return Task.FromResult(Error("ProjectName must start with a letter or underscore and contain only letters, numbers, or underscores."));

        string parentFolder = args.Length == 2 ? Path.GetFullPath(args[1]) : Directory.GetCurrentDirectory();
        string projectFolder = Path.Combine(parentFolder, projectName);

        if (Directory.Exists(projectFolder) && Directory.EnumerateFileSystemEntries(projectFolder).Any())
            return Task.FromResult(Error($"Target folder is not empty: {projectFolder}"));

        Directory.CreateDirectory(projectFolder);
        Directory.CreateDirectory(Path.Combine(projectFolder, "Builds"));

        string engineProject = LocateEngineProject();
        ProjectManifest manifest = new()
        {
            Name = projectName,
            EngineProject = engineProject,
            BuildFolder = "Builds"
        };

        File.WriteAllText(Path.Combine(projectFolder, "fxe.project.json"), JsonSerializer.Serialize(manifest, JsonOptions));
        File.WriteAllText(Path.Combine(projectFolder, $"{projectName}.csproj"), CreateProjectFile(engineProject));
        File.WriteAllText(Path.Combine(projectFolder, "Main.cs"), CreateMainSource(projectName));
        File.WriteAllText(Path.Combine(projectFolder, "Game.cs"), CreateGameSource(projectName));

        Console.WriteLine($"Created FoxEngine project: {projectFolder}");
        return Task.FromResult(0);
    }

    private static int ShellInit(string[] args)
    {
        if (args.Length != 1 || !string.Equals(args[0], "powershell", StringComparison.OrdinalIgnoreCase))
            return Error("Usage: fxe shell-init powershell");

        Console.WriteLine("""
        function fxe {
            $fxeExe = Join-Path $env:USERPROFILE ".dotnet\tools\fxe.exe"
            if (-not (Test-Path -LiteralPath $fxeExe)) {
                Write-Error "fxe.exe was not found at $fxeExe"
                return
            }

            if ($args.Count -ge 2 -and $args[0] -eq "new") {
                $output = & $fxeExe @args 2>&1
                $exitCode = $LASTEXITCODE
                $output | ForEach-Object { Write-Host $_ }

                if ($exitCode -eq 0) {
                    $createdLine = $output | Where-Object { $_ -like "Created FoxEngine project:*" } | Select-Object -Last 1
                    if ($createdLine) {
                        $createdPath = $createdLine -replace "^Created FoxEngine project:\s*", ""
                        if (Test-Path -LiteralPath $createdPath) {
                            Set-Location -LiteralPath $createdPath
                        }
                    }
                }

                $global:LASTEXITCODE = $exitCode
                return
            }

            & $fxeExe @args
            $global:LASTEXITCODE = $LASTEXITCODE
        }
        """);
        return 0;
    }

    private static async Task<int> DoctorAsync()
    {
        Console.WriteLine("FoxEngine doctor");
        Console.WriteLine($"dotnet: {(await RunProcessAsync("dotnet", "--version", Directory.GetCurrentDirectory(), echo: false)).Trim()}");

        string? manifestPath = FindManifest(Directory.GetCurrentDirectory());
        if (manifestPath is null)
        {
            Console.WriteLine("project: none found");
            string? engineProject = Environment.GetEnvironmentVariable("FXE_ENGINE_PROJECT");
            Console.WriteLine($"engine: {engineProject ?? "not configured"}");
            Console.WriteLine($"engine exists: {(!string.IsNullOrWhiteSpace(engineProject) && File.Exists(engineProject))}");
            return 0;
        }

        ProjectManifest manifest = LoadManifest(Path.GetDirectoryName(manifestPath)!);
        Console.WriteLine($"project: {manifest.Name}");
        Console.WriteLine($"engine: {manifest.EngineProject}");
        Console.WriteLine($"engine exists: {File.Exists(manifest.EngineProject)}");
        Console.WriteLine($"build folder: {Path.Combine(Path.GetDirectoryName(manifestPath)!, manifest.BuildFolder)}");
        return 0;
    }

    private static Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0)
            return Task.FromResult(Error("Usage: fxe run test | fxe run build [optionalSaveFolder]"));

        return args[0].ToLowerInvariant() switch
        {
            "test" => RunTestAsync(args.Skip(1).ToArray()),
            "build" => BuildAsync(args.Skip(1).ToArray()),
            _ => Task.FromResult(Error($"Unknown run command '{args[0]}'."))
        };
    }

    private static async Task<int> RunTestAsync(string[] args)
    {
        if (args.Length > 1)
            return Error("Usage: fxe run test [seconds]");

        double? seconds = null;
        if (args.Length == 1)
        {
            if (!double.TryParse(args[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double parsedSeconds) ||
                parsedSeconds <= 0.0)
            {
                return Error("Test runtime seconds must be a number greater than zero.");
            }

            seconds = parsedSeconds;
        }

        string projectRoot = FindProjectRootOrThrow();
        string sandbox = Path.Combine(Path.GetTempPath(), "fxe-sandbox-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(sandbox);

        try
        {
            string output = Path.Combine(sandbox, "app");
            int publishCode = await RunProcessForwardingAsync(
                "dotnet",
                $"publish \"{FindProjectFile(projectRoot)}\" -c Debug -o \"{output}\"",
                projectRoot);

            if (publishCode != 0)
                return publishCode;

            string executable = FindExecutable(output);
            string runArguments = seconds is null
                ? "--fxe-test"
                : $"--fxe-test --fxe-test-seconds {seconds.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
            return await RunProcessForwardingAsync(executable, runArguments, output);
        }
        finally
        {
            DeleteSandbox(sandbox);
        }
    }

    private static async Task<int> BuildAsync(string[] args)
    {
        if (args.Length > 1)
            return Error("Usage: fxe build [optionalSaveFolder]");

        string projectRoot = FindProjectRootOrThrow();
        ProjectManifest manifest = LoadManifest(projectRoot);
        string output = args.Length == 1
            ? Path.GetFullPath(args[0])
            : Path.Combine(projectRoot, manifest.BuildFolder);

        Directory.CreateDirectory(output);

        return await RunProcessForwardingAsync(
            "dotnet",
            $"publish \"{FindProjectFile(projectRoot)}\" -c Release -o \"{output}\"",
            projectRoot);
    }

    private static string LocateEngineProject()
    {
        string? configuredProject = Environment.GetEnvironmentVariable("FXE_ENGINE_PROJECT");
        if (!string.IsNullOrWhiteSpace(configuredProject) && File.Exists(configuredProject))
            return Path.GetFullPath(configuredProject);

        string? current = AppContext.BaseDirectory;

        while (!string.IsNullOrWhiteSpace(current))
        {
            string candidate = Path.Combine(current, "FoxEngine.csproj");
            if (File.Exists(candidate))
                return Path.GetFullPath(candidate);

            current = Directory.GetParent(current)?.FullName;
        }

        current = Directory.GetCurrentDirectory();
        while (!string.IsNullOrWhiteSpace(current))
        {
            string candidate = Path.Combine(current, "FoxEngine.csproj");
            if (File.Exists(candidate))
                return Path.GetFullPath(candidate);

            current = Directory.GetParent(current)?.FullName;
        }

        throw new InvalidOperationException("Could not locate FoxEngine.csproj. Set FXE_ENGINE_PROJECT to your FoxEngine.csproj path.");
    }

    private static string? FindManifest(string start)
    {
        string? current = Path.GetFullPath(start);

        while (!string.IsNullOrWhiteSpace(current))
        {
            string candidate = Path.Combine(current, "fxe.project.json");
            if (File.Exists(candidate))
                return candidate;

            current = Directory.GetParent(current)?.FullName;
        }

        return null;
    }

    private static string FindProjectRootOrThrow()
    {
        string? manifest = FindManifest(Directory.GetCurrentDirectory());
        if (manifest is null)
            throw new InvalidOperationException("No fxe.project.json found in this folder or its parents.");

        return Path.GetDirectoryName(manifest)!;
    }

    private static ProjectManifest LoadManifest(string projectRoot)
    {
        string path = Path.Combine(projectRoot, "fxe.project.json");
        ProjectManifest? manifest = JsonSerializer.Deserialize<ProjectManifest>(File.ReadAllText(path), JsonOptions);
        return manifest ?? throw new InvalidOperationException("fxe.project.json is invalid.");
    }

    private static string FindProjectFile(string projectRoot)
    {
        string[] projects = Directory.GetFiles(projectRoot, "*.csproj", SearchOption.TopDirectoryOnly);
        if (projects.Length != 1)
            throw new InvalidOperationException("Expected exactly one .csproj in the FoxEngine project folder.");

        return projects[0];
    }

    private static string FindExecutable(string output)
    {
        string extension = OperatingSystem.IsWindows() ? ".exe" : string.Empty;
        string[] executables = Directory.GetFiles(output, "*" + extension, SearchOption.TopDirectoryOnly)
            .Where(path => !Path.GetFileName(path).StartsWith("FoxEngine", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (executables.Length > 0)
            return executables[0];

        string dll = Directory.GetFiles(output, "*.dll", SearchOption.TopDirectoryOnly)
            .First(path => !Path.GetFileName(path).StartsWith("FoxEngine", StringComparison.OrdinalIgnoreCase));

        return OperatingSystem.IsWindows() ? "dotnet" : dll;
    }

    private static async Task<string> RunProcessAsync(string fileName, string arguments, string workingDirectory, bool echo)
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        using Process process = Process.Start(startInfo) ?? throw new InvalidOperationException($"Failed to start '{fileName}'.");
        string output = await process.StandardOutput.ReadToEndAsync();
        string error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (echo)
        {
            Console.Write(output);
            Console.Error.Write(error);
        }

        if (process.ExitCode != 0)
            throw new InvalidOperationException(error.Trim());

        return output;
    }

    private static async Task<int> RunProcessForwardingAsync(string fileName, string arguments, string workingDirectory)
    {
        if (fileName == "dotnet" && arguments == "--fxe-test")
            throw new InvalidOperationException("Internal executable resolution failed.");

        ProcessStartInfo startInfo = new()
        {
            FileName = fileName,
            Arguments = fileName == "dotnet" && arguments == "--fxe-test"
                ? string.Empty
                : arguments,
            WorkingDirectory = workingDirectory,
            UseShellExecute = false
        };

        using Process process = Process.Start(startInfo) ?? throw new InvalidOperationException($"Failed to start '{fileName}'.");
        await process.WaitForExitAsync();
        return process.ExitCode;
    }

    private static void DeleteSandbox(string sandbox)
    {
        string fullSandbox = Path.GetFullPath(sandbox);
        string temp = Path.GetFullPath(Path.GetTempPath());

        if (!fullSandbox.StartsWith(temp, StringComparison.OrdinalIgnoreCase) ||
            !Path.GetFileName(fullSandbox).StartsWith("fxe-sandbox-", StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Refusing to delete non-sandbox folder: {fullSandbox}");
        }

        if (Directory.Exists(fullSandbox))
            Directory.Delete(fullSandbox, recursive: true);
    }

    private static bool IsValidProjectName(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !(char.IsLetter(value[0]) || value[0] == '_'))
            return false;

        return value.All(c => char.IsLetterOrDigit(c) || c == '_');
    }

    private static string CreateProjectFile(string engineProject)
    {
        return $$"""
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net8.0</TargetFramework>
            <ImplicitUsings>enable</ImplicitUsings>
            <Nullable>enable</Nullable>
            <LangVersion>latest</LangVersion>
          </PropertyGroup>

          <ItemGroup>
            <ProjectReference Include="{{engineProject}}" />
          </ItemGroup>
        </Project>
        """;
    }

    private static string CreateMainSource(string projectName)
    {
        return $$"""
        using FoxEngine.Contracts.Windowing;
        using FoxEngine.Contracts.Capabilities;
        using FoxEngine.Contracts.Graphics;
        using FoxEngine.Runtime;
        using FoxEngine.Types;
        using FoxEngine.Windowing;

        namespace {{projectName}};

        public static class MainApp
        {
            private static readonly GameModuleSettings Settings = new()
            {
                Window = new WindowDescriptor
                {
                    Title = "{{projectName}}",
                    Width = 1280,
                    Height = 720,
                    Mode = WindowMode.Windowed,
                    Resizable = true,
                    Visible = true
                }
            };

            public static int Main(string[] args)
            {
                FoxGame[] scripts =
                [
                    new Game()
                ];

                return FoxEngineApp.Run(
                    new ScriptHost(scripts, Settings),
                    args,
                    modules =>
                    {
                        modules.Windowing = new WindowingModule(Settings.Window);
                    });
            }
        }

        internal sealed class ScriptHost : FoxGame
        {
            private readonly FoxGame[] scripts;
            private readonly GameModuleSettings settings;
            private readonly MainRenderer2D renderer = new();
            private IRenderer3D renderer3D = null!;
            private bool scriptsBound;

            public ScriptHost(FoxGame[] scripts, GameModuleSettings settings)
            {
                this.scripts = scripts;
                this.settings = settings;
            }

            public override void OnExist()
            {
                BindScripts();
                RunScripts(script => script.OnExist());
            }

            public override void OnEnable()
            {
                BindScripts();
                RunScripts(script => script.OnEnable());
            }

            public override void OnFirstUpdate()
            {
                BindScripts();
                renderer.Initialize(Context);
                renderer3D = Context.Capabilities.GetRequired<IRenderer3D>(Capabilities.Renderer3D);
                RunScripts(script => script.OnFirstUpdate());
            }

            public override void OnUpdate()
            {
                RunScripts(script => script.OnUpdate());
                renderer.Render(Context, settings, render => RunScripts(script => script.OnRender(render)));
                RunScripts(script => script.OnRender3D(renderer3D));
            }

            public override void OnFixedUpdate()
            {
                RunScripts(script => script.OnFixedUpdate());
            }

            public override void OnDisable()
            {
                RunScripts(script => script.OnDisable());
            }

            public override void OnDestroy()
            {
                RunScripts(script => script.OnDestroy());
            }

            private void BindScripts()
            {
                if (scriptsBound)
                    return;

                for (int i = 0; i < scripts.Length; i++)
                    scripts[i].BindContext(Context);

                scriptsBound = true;
            }

            private void RunScripts(Action<FoxGame> action)
            {
                for (int i = 0; i < scripts.Length; i++)
                    action(scripts[i]);
            }
        }

        internal sealed record GameModuleSettings
        {
            public required WindowDescriptor Window { get; init; }
        }

        internal sealed class MainRenderer2D
        {
            private IRenderer2D renderer = null!;

            public void Initialize(GameContext context)
            {
                renderer = context.Capabilities.GetRequired<IRenderer2D>(Capabilities.Renderer2D);
            }

            public void Render(GameContext context, GameModuleSettings settings, Action<IRenderer2D> drawContent)
            {
                Render2DBeginInfo beginInfo = new()
                {
                    ViewSize = new Vec2(settings.Window.Width, settings.Window.Height),
                    ClearColor = Color.Black,
                    ClearTarget = true
                };

                Camera2D.Main.ViewSize = beginInfo.ViewSize;
                renderer.Begin(beginInfo);
                drawContent(renderer);
                DrawOverlay(context, renderer, settings);
                renderer.End();
            }

            private static void DrawOverlay(GameContext context, IRenderer2D renderer, GameModuleSettings settings)
            {
            }
        }
        """;
    }

    private static string CreateGameSource(string projectName)
    {
        return $$"""
        using FoxEngine.Collision;
        using FoxEngine.Contracts.Capabilities;
        using FoxEngine.Contracts.Collision;
        using FoxEngine.Contracts.Diagnostics;
        using FoxEngine.Contracts.Graphics;
        using FInput = FoxEngine.Input.Input;
        using FoxEngine.Runtime;
        using FoxEngine.Types;
        using FoxEngine.UI;

        namespace {{projectName}};

        public sealed class Game : FoxGame
        {
            private struct Player
            {
                public float speed;
                public Transform2D transform;
                public RenderPolygon2D polygon;
                public DrawPolygonOptions dpo;
                public Collider2D collider;
            }

            private Player player;
            private int clickedCount;
            private ImageHandle uiImage;
            private IRenderer3D renderer3D = null!;
            private Camera3DHandle camera3D;
            private MeshHandle cubeMesh;
            private TextureHandle checkerTexture;
            private MaterialHandle texturedMaterial;
            private MaterialHandle coloredMaterial;
            private float rotation;

            public override void OnExist()
            {
                Context.Logger.Log(EngineLogLevel.Info, "Game exists.");
            }

            public override void OnEnable()
            {
            }

            public override void OnFirstUpdate()
            {
                player = new Player
                {
                    speed = 50.0f,
                    transform = new Transform2D(Vec2.Zero, 0.0f, Vec2.One),
                    polygon = RenderPolygon2D.Square(32.0f),
                    dpo = new DrawPolygonOptions
                    {
                        FillColor = Color.Red,
                        OutlineColor = Color.White,
                        OutlineThickness = 2.0f,
                        FillMode = PolygonFillMode.FillAndOutline,
                        Layer = 0
                    },
                    collider = Collision2D.AddBox(Vec2.Zero, new Vec2(32.0f), CollisionLayer.layer1)
                };

                renderer3D = Context.Capabilities.GetRequired<IRenderer3D>(Capabilities.Renderer3D);
                camera3D = renderer3D.CreatePerspectiveCamera(
                    new Vec3(0.0f, 0.0f, -6.0f),
                    Quat.Identity,
                    60.0f,
                    1280.0f / 720.0f,
                    0.1f,
                    100.0f);
                cubeMesh = renderer3D.CreateCubeMesh();
                checkerTexture = renderer3D.CreateCheckerTexture(64, 64, 8);
                ShaderHandle shader = renderer3D.CreateShader("Sample/Unlit", "float4 PSMain() : SV_TARGET { return 1; }");
                texturedMaterial = renderer3D.CreateMaterial(shader, Color.White, checkerTexture);
                coloredMaterial = renderer3D.CreateMaterial(shader, new Color(0.2f, 0.7f, 1.0f, 1.0f), default);
            }

            public override void OnUpdate()
            {
                Vec2 movement = FInput.GetAxis2D(FInput.iaction.move);

                player.transform.pos += movement * player.speed * Context.Clock.Time.DeltaSeconds;
                player.collider.position = player.transform.pos;
                rotation += Context.Clock.Time.DeltaSeconds;
            }

            public override void OnFixedUpdate()
            {
            }

            public override void OnRender(IRenderer2D renderer)
            {
                if (!uiImage.IsValid)
                    uiImage = CreateDebugImage(renderer);

                renderer.DrawPolygon(player.polygon, player.transform, player.dpo);
                renderer.DrawLine(
                    player.transform.pos,
                    player.transform.pos + Vec2.Right * 48.0f,
                    new DrawLineOptions { Color = Color.White, Thickness = 2.0f, Layer = 1 });

                DrawDebugUi(renderer);
            }

            public override void OnRender3D(IRenderer3D renderer)
            {
                renderer.Begin(new Render3DBeginInfo
                {
                    Camera = camera3D,
                    ViewSize = new Vec2(1280.0f, 720.0f),
                    ClearColor = new Color(0.04f, 0.05f, 0.08f, 1.0f),
                    ClearTarget = true,
                    ClearDepth = true
                });

                renderer.DrawMesh(
                    cubeMesh,
                    texturedMaterial,
                    new Transform3D(new Vec3(-0.75f, 0.0f, 0.0f), Quat.FromEuler(rotation * 0.35f, rotation, 0.0f), new Vec3(1.1f)),
                    new DrawMeshOptions { CullMode = CullMode.Back, DepthMode = DepthMode.ReadWrite });

                renderer.DrawMesh(
                    cubeMesh,
                    coloredMaterial,
                    new Transform3D(new Vec3(0.75f, 0.0f, 0.65f), Quat.FromEuler(rotation * 0.25f, -rotation * 0.6f, 0.0f), new Vec3(1.0f)),
                    new DrawMeshOptions { CullMode = CullMode.Back, DepthMode = DepthMode.ReadWrite, Layer = 1 });

                renderer.End();

                if (Context.Clock.Time.FrameIndex % 120UL == 0UL)
                {
                    Renderer3DStats stats = renderer.GetStats();
                    Context.Logger.Log(EngineLogLevel.Info, $"Renderer3D meshes={stats.VisibleMeshes}/{stats.SubmittedMeshes} drawCalls={stats.DrawCalls} batches={stats.Batches}");
                }
            }

            private void DrawDebugUi(IRenderer2D renderer)
            {
                Ui.Begin(new UiBeginInfo
                {
                    ViewSize = new Vec2(1280.0f, 720.0f),
                    DpiScale = 1.0f
                });

                Ui.BeginPanel("Debug", new Rect(20.0f, 20.0f, 420.0f, 390.0f));
                Ui.Label("FoxEngine UI Test");
                Ui.RichText(
                    "[b]Rich text[/] [color=#48A7FFFF]wraps[/] and keeps [i]styled runs[/] intact.",
                    new Rect(32.0f, 52.0f, 360.0f, 48.0f),
                    new UiTextStyle
                    {
                        Font = UiFontRegistry.Shared.DefaultFont,
                        Size = 14.0f,
                        Color = Color.White,
                        Weight = 400,
                        Layer = 21
                    });
                Ui.Label($"Mouse: {Ui.Input.MousePosition.x:0}, {Ui.Input.MousePosition.y:0}");
                Ui.Label($"Delta: {Ui.Input.MouseDelta.x:0}, {Ui.Input.MouseDelta.y:0}");
                Ui.Label($"Wheel: {Ui.Input.MouseWheelDelta:0.00}");

                if (Ui.Button("Click Me"))
                    clickedCount++;

                Ui.Label($"Clicked Count: {clickedCount}");
                Ui.Label($"Button Hovered: {Ui.LastInteraction.Hovered}");
                Ui.Label($"Button Held: {Ui.LastInteraction.Held}");
                Ui.Label($"Button Released: {Ui.LastInteraction.Released}");
                Ui.Label($"UI Commands: {Ui.Stats.SubmittedCommands}");
                Ui.Label($"UI Buttons: {Ui.Stats.ButtonCount}");

                Renderer2DStats renderStats = renderer.GetStats();
                Ui.Label($"Renderer Draw Calls: {renderStats.DrawCalls}");
                Ui.Label($"Renderer Batches: {renderStats.Batches}");
                Ui.EndPanel();

                Ui.Rectangle(new Rect(420.0f, 20.0f, 96.0f, 48.0f), new Color(0.18f, 0.52f, 0.86f, 1.0f), 4.0f, 2);
                Ui.Circle(new Vec2(560.0f, 44.0f), 24.0f, new Color(0.85f, 0.28f, 0.18f, 1.0f), 24, 2);
                Ui.Image(uiImage, new Rect(620.0f, 20.0f, 64.0f, 64.0f), Color.White, 2);
                Ui.PushClip(new Rect(420.0f, 92.0f, 180.0f, 38.0f));
                Ui.Rectangle(new Rect(400.0f, 100.0f, 260.0f, 20.0f), new Color(0.2f, 0.8f, 0.42f, 1.0f), 0.0f, 3);
                Ui.PopClip();

                Ui.End();
            }

            private static ImageHandle CreateDebugImage(IRenderer2D renderer)
            {
                const int width = 16;
                const int height = 16;
                byte[] pixels = new byte[width * height * 4];
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int i = ((y * width) + x) * 4;
                        bool bright = ((x / 4) + (y / 4)) % 2 == 0;
                        pixels[i] = bright ? (byte)255 : (byte)40;
                        pixels[i + 1] = bright ? (byte)255 : (byte)120;
                        pixels[i + 2] = bright ? (byte)255 : (byte)220;
                        pixels[i + 3] = 255;
                    }
                }

                return renderer.CreateImage(width, height, pixels);
            }

            public override void OnDisable()
            {
            }

            public override void OnDestroy()
            {
            }
        }
        """;
    }

    private static int Usage()
    {
        Console.WriteLine("""
        FoxEngine CLI

        Commands:
          fxe new ProjectName [optionalProjectFolder]
          fxe doctor
          fxe shell-init powershell
          fxe run test [seconds]
          fxe run build [optionalSaveFolder]
          fxe build [optionalSaveFolder]
        """);
        return 0;
    }

    private static int Error(string message)
    {
        Console.Error.WriteLine($"fxe: {message}");
        return 1;
    }
}

internal sealed record ProjectManifest
{
    public required string Name { get; init; }
    public required string EngineProject { get; init; }
    public string BuildFolder { get; init; } = "Builds";
}
