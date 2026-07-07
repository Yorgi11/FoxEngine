using FoxEngine.Contracts.Modules;
using FoxEngine.Collision;
using FoxEngine.Input;
using FoxEngine.Physics3D;
using FoxEngine.Renderer2D;
using FoxEngine.Renderer3D;
using FoxEngine.UI;
using FoxEngine.UI.Renderer2D;
using FoxEngine.Windowing;

namespace FoxEngine.Runtime;

public static class FoxEngineApp
{
    public static int Run<TGame>(string[] args)
        where TGame : FoxGame, new()
    {
        return Run(new TGame(), args);
    }

    public static int Run(
        FoxGame game,
        string[] args,
        Action<FoxEngineAppModules>? configureModules = null)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(args);

        FoxEngineAppModules modules = FoxEngineAppModules.CreateDefault();
        configureModules?.Invoke(modules);
        modules.FillMissingWithFallbacks();

        using Engine engine = Engine.CreateBuilder(args)
            .AddModule(modules.Windowing!)
            .AddModule(modules.Input!)
            .AddModule(modules.Collision2D!)
            .AddModule(modules.Collision3D!)
            .AddModule(modules.Physics3D!)
            .AddModule(modules.Renderer2D!)
            .AddModule(modules.Renderer3D!)
            .AddModule(modules.UiDrawBackend!)
            .AddModule(modules.Ui!)
            .AddGame(game)
            .Build();

        return engine.Run(CreateRunOptions(args));
    }

    public static EngineRunOptions CreateRunOptions(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        if (!args.Contains("--fxe-test", StringComparer.OrdinalIgnoreCase))
            return new EngineRunOptions();

        return new EngineRunOptions
        {
            RunUntilStopRequested = false,
            MaxRunSeconds = ReadTestSeconds(args),
            TargetFramesPerSecond = 60
        };
    }

    private static double ReadTestSeconds(string[] args)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], "--fxe-test-seconds", StringComparison.OrdinalIgnoreCase) &&
                double.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double seconds) &&
                seconds > 0.0)
            {
                return seconds;
            }
        }

        return 1.0 / 60.0;
    }
}

public sealed class FoxEngineAppModules
{
    public IEngineModule? Windowing { get; set; }
    public IEngineModule? Input { get; set; }
    public IEngineModule? Collision2D { get; set; }
    public IEngineModule? Collision3D { get; set; }
    public IEngineModule? Physics3D { get; set; }
    public IEngineModule? Renderer2D { get; set; }
    public IEngineModule? Renderer3D { get; set; }
    public IEngineModule? UiDrawBackend { get; set; }
    public IEngineModule? Ui { get; set; }

    public static FoxEngineAppModules CreateDefault()
    {
        FoxEngineAppModules modules = new()
        {
            Windowing = TryCreate(() => new WindowingModule(), () => new FallbackWindowingModule()),
            Input = TryCreate(() => new InputModule(), () => new FallbackInputModule()),
            Collision2D = TryCreate(() => new Collision2DModule(), () => new FallbackCollision2DModule()),
            Collision3D = TryCreate(() => new Collision3DModule(), () => new FallbackCollision3DModule()),
            Physics3D = TryCreate(() => new Physics3DModule(), () => new Physics3DModule()),
            Renderer2D = TryCreate(() => new Renderer2DModule(), () => new FallbackRenderer2DModule()),
            Renderer3D = TryCreate(() => new Renderer3DModule(), () => new FallbackRenderer3DModule()),
            UiDrawBackend = TryCreate(() => new UiRenderer2DAdapterModule(), () => new FallbackUiDrawBackendModule()),
            Ui = TryCreate(() => new UiModule(), () => new FallbackUiModule())
        };

        return modules;
    }

    public void FillMissingWithFallbacks()
    {
        Windowing ??= new FallbackWindowingModule();
        Input ??= new FallbackInputModule();
        Collision2D ??= new FallbackCollision2DModule();
        Collision3D ??= new FallbackCollision3DModule();
        Physics3D ??= new Physics3DModule();
        Renderer2D ??= new FallbackRenderer2DModule();
        Renderer3D ??= new FallbackRenderer3DModule();
        UiDrawBackend ??= new FallbackUiDrawBackendModule();
        Ui ??= new FallbackUiModule();
    }

    private static IEngineModule TryCreate(
        Func<IEngineModule> createPrimary,
        Func<IEngineModule> createFallback)
    {
        try
        {
            return createPrimary();
        }
        catch
        {
            return createFallback();
        }
    }
}
