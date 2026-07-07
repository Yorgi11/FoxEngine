using FoxEngine.Contracts.Diagnostics;
using FoxEngine.Contracts.Modules;

namespace FoxEngine.Runtime;

public sealed class EngineBuilder
{
    private readonly List<IEngineModule> modules = new();
    private FoxGame? game;
    private IEngineLogger? logger;
    private EngineBuildOptions options;

    public EngineBuilder()
    {
        options = new EngineBuildOptions();
    }

    internal EngineBuilder(string[] args)
    {
        options = new EngineBuildOptions { Args = args };
    }

    public EngineBuilder AddModule(IEngineModule module)
    {
        ArgumentNullException.ThrowIfNull(module);

        if (modules.Contains(module))
            throw new ArgumentException("The same module instance cannot be added twice.", nameof(module));

        modules.Add(module);
        return this;
    }

    public EngineBuilder AddModules(IEnumerable<IEngineModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);

        foreach (IEngineModule module in modules)
            AddModule(module);

        return this;
    }

    public EngineBuilder AddGame<TGame>()
        where TGame : FoxGame, new()
    {
        return AddGame(new TGame());
    }

    public EngineBuilder AddGame(FoxGame game)
    {
        ArgumentNullException.ThrowIfNull(game);

        if (this.game is not null)
            throw new InvalidOperationException("Exactly one game can be added.");

        this.game = game;
        return this;
    }

    public EngineBuilder UseLogger(IEngineLogger logger)
    {
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        return this;
    }

    public EngineBuilder UseOptions(EngineBuildOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        return this;
    }

    public Engine Build()
    {
        options.Validate();

        if (game is null)
            throw new EngineException("Engine build requires exactly one game instance.");

        IEngineLogger resolvedLogger = logger ?? new ConsoleEngineLogger();
        ModuleManager moduleManager = new(modules, resolvedLogger);
        ValidationResult validationResult = options.ValidateModulesOnBuild
            ? moduleManager.Validate()
            : new ValidationResult();

        if (!validationResult.Succeeded && options.ThrowOnValidationFailure)
            throw new RuntimeValidationException(validationResult);

        CapabilityRegistry registry = new();
        moduleManager.RegisterCapabilities(registry);
        CapabilityResolver resolver = new(registry);
        EngineClock clock = new(options.FixedDeltaSeconds);
        RuntimeResourceRegistry resources = new();
        RuntimeModuleContext moduleContext = new(
            resolver,
            resolvedLogger,
            clock,
            resources,
            options.IsHeadless);

        Engine engine = new(
            game,
            moduleManager,
            registry,
            resolver,
            clock,
            resolvedLogger,
            resources,
            moduleContext,
            options,
            validationResult);

        game.BindContext(new GameContext(
            resolver,
            resolvedLogger,
            clock,
            resources,
            options.IsHeadless,
            engine.RequestStop));

        return engine;
    }
}
