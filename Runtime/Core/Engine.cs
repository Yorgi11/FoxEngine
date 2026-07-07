using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Diagnostics;
using FoxEngine.Contracts.Resources;
using FoxEngine.Contracts.Runtime;
using FoxEngine.Contracts.Windowing;

namespace FoxEngine.Runtime;

public sealed class Engine : IDisposable, IAsyncDisposable
{
    private readonly FoxGame game;
    private readonly ModuleManager moduleManager;
    private readonly CapabilityRegistry capabilityRegistry;
    private readonly RuntimeModuleContext moduleContext;
    private readonly EngineBuildOptions buildOptions;
    private readonly IEngineLogger logger;
    private readonly RuntimeResourceRegistry resources;
    private bool stopRequested;
    private bool disposed;
    private bool gameEnabled;
    private bool gameDestroyed;

    internal Engine(
        FoxGame game,
        ModuleManager moduleManager,
        CapabilityRegistry capabilityRegistry,
        CapabilityResolver capabilityResolver,
        EngineClock clock,
        IEngineLogger logger,
        RuntimeResourceRegistry resources,
        RuntimeModuleContext moduleContext,
        EngineBuildOptions buildOptions,
        ValidationResult validationResult)
    {
        this.game = game;
        this.moduleManager = moduleManager;
        this.capabilityRegistry = capabilityRegistry;
        Capabilities = capabilityResolver;
        Clock = clock;
        this.logger = logger;
        this.resources = resources;
        this.moduleContext = moduleContext;
        this.buildOptions = buildOptions;
        ValidationResult = validationResult;
        State = EngineState.Built;
    }

    public static EngineBuilder CreateBuilder() => new();

    public static EngineBuilder CreateBuilder(string[] args) => new(args);

    public EngineState State { get; private set; } = EngineState.Created;
    public GameContext GameContext => game.Context;
    public ICapabilityResolver Capabilities { get; }
    public IEngineClock Clock { get; }
    public ValidationResult ValidationResult { get; }
    public IReadOnlyCollection<RegisteredCapability> RegisteredCapabilities => capabilityRegistry.Registered;
    public IResourceRegistry Resources => resources;

    public int Run()
    {
        return Run(new EngineRunOptions());
    }

    public int Run(EngineRunOptions options)
    {
        return RunAsync(options).AsTask().GetAwaiter().GetResult();
    }

    public async ValueTask<int> RunAsync(EngineRunOptions options)
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        if (!ValidationResult.Succeeded)
            return (int)EngineExitCode.ValidationFailed;

        EngineExitCode exitCode = EngineExitCode.Success;

        try
        {
            State = EngineState.Starting;
            game.OnExist();

            await moduleManager.ConfigureAsync(new ModuleConfig(), options.CancellationToken);
            await moduleManager.InitializeAsync(moduleContext, options.CancellationToken);
            await moduleManager.StartAsync(moduleContext, options.CancellationToken);

            game.OnEnable();
            gameEnabled = true;
            State = EngineState.Running;

            await RunLoopAsync(options);
        }
        catch (OperationCanceledException)
        {
            exitCode = EngineExitCode.Success;
        }
        catch (EngineException exception)
        {
            exitCode = State == EngineState.Running ? EngineExitCode.RuntimeError : EngineExitCode.StartupFailed;
            logger.Log(EngineLogLevel.Error, "Engine lifecycle failed.", exception);
            State = EngineState.Failed;
        }
        catch (Exception exception)
        {
            exitCode = State == EngineState.Running ? EngineExitCode.RuntimeError : EngineExitCode.StartupFailed;
            logger.Log(EngineLogLevel.Error, "Unexpected engine failure.", exception);
            State = EngineState.Failed;
        }

        EngineExitCode shutdownCode = await ShutdownAsync(options.CancellationToken);
        if (exitCode == EngineExitCode.Success && shutdownCode != EngineExitCode.Success)
            exitCode = shutdownCode;

        return (int)exitCode;
    }

    public void RequestStop()
    {
        stopRequested = true;
    }

    public void Dispose()
    {
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    public async ValueTask DisposeAsync()
    {
        if (disposed)
            return;

        if (State is EngineState.Running or EngineState.Starting)
            RequestStop();

        try
        {
            await moduleManager.DisposeAsync();
        }
        catch (Exception exception)
        {
            logger.Log(EngineLogLevel.Error, "Module disposal failed.", exception);
        }

        disposed = true;
        State = EngineState.Disposed;
        GC.SuppressFinalize(this);
    }

    private async ValueTask RunLoopAsync(EngineRunOptions options)
    {
        FrameTimer timer = new();
        FixedStepScheduler fixedStepScheduler = new(buildOptions.FixedDeltaSeconds, buildOptions.MaxFixedStepsPerFrame);
        bool firstUpdateCalled = false;
        int frames = 0;
        double elapsedSeconds = 0.0;

        timer.Start();

        while (ShouldContinue(options, frames, elapsedSeconds))
        {
            options.CancellationToken.ThrowIfCancellationRequested();
            float delta = timer.Tick();
            elapsedSeconds += delta;

            if (!options.RunUntilStopRequested && options.MaxFrames is null && options.MaxRunSeconds is null)
                break;

            ((EngineClock)Clock).BeginFrame(delta);
            moduleManager.Update(Clock.Time);

            if (Capabilities.TryGet(Contracts.Capabilities.Capabilities.Windowing, out IWindowSystem? windowing) &&
                windowing.IsCloseRequested)
            {
                RequestStop();
                break;
            }

            if (!firstUpdateCalled)
            {
                game.OnFirstUpdate();
                firstUpdateCalled = true;
            }

            game.OnUpdate();

            int fixedSteps = fixedStepScheduler.AccumulateAndGetStepCount(delta);
            for (int i = 0; i < fixedSteps; i++)
            {
                game.OnFixedUpdate();
                ((EngineClock)Clock).AdvanceFixedFrame();
            }

            frames++;
            DelayForFramePacing(delta, options.TargetFramesPerSecond, options.CancellationToken);
        }

        await ValueTask.CompletedTask;
    }

    private bool ShouldContinue(EngineRunOptions options, int frames, double elapsedSeconds)
    {
        if (stopRequested || GameContext.StopRequested || options.CancellationToken.IsCancellationRequested)
            return false;

        if (options.MaxFrames is int maxFrames && frames >= maxFrames)
            return false;

        if (options.MaxRunSeconds is double maxRunSeconds && elapsedSeconds >= maxRunSeconds)
            return false;

        return options.RunUntilStopRequested || options.MaxFrames is not null || options.MaxRunSeconds is not null;
    }

    private static void DelayForFramePacing(float frameSeconds, int targetFramesPerSecond, CancellationToken cancellationToken)
    {
        if (targetFramesPerSecond <= 0)
        {
            Thread.Yield();
            return;
        }

        double targetSeconds = 1.0 / targetFramesPerSecond;
        double delaySeconds = targetSeconds - frameSeconds;
        if (delaySeconds <= 0.0)
        {
            Thread.Yield();
            return;
        }

        cancellationToken.WaitHandle.WaitOne(TimeSpan.FromSeconds(delaySeconds));
        cancellationToken.ThrowIfCancellationRequested();
    }

    private async ValueTask<EngineExitCode> ShutdownAsync(CancellationToken cancellationToken)
    {
        if (State == EngineState.Disposed || State == EngineState.Stopped)
            return EngineExitCode.Success;

        State = EngineState.Stopping;
        EngineExitCode exitCode = EngineExitCode.Success;

        try
        {
            if (gameEnabled)
            {
                game.OnDisable();
                gameEnabled = false;
            }
        }
        catch (Exception exception)
        {
            exitCode = EngineExitCode.ShutdownError;
            logger.Log(EngineLogLevel.Error, "Game disable failed.", exception);
        }

        try
        {
            await moduleManager.StopAsync(moduleContext, cancellationToken);
        }
        catch (Exception exception)
        {
            exitCode = EngineExitCode.ShutdownError;
            logger.Log(EngineLogLevel.Error, "Module stop failed.", exception);
        }

        try
        {
            if (!gameDestroyed)
            {
                game.OnDestroy();
                gameDestroyed = true;
            }
        }
        catch (Exception exception)
        {
            exitCode = EngineExitCode.ShutdownError;
            logger.Log(EngineLogLevel.Error, "Game destroy failed.", exception);
        }

        if (State != EngineState.Failed)
            State = EngineState.Stopped;

        return exitCode;
    }
}
