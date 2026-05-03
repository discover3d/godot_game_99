using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Microsoft.Extensions.DependencyInjection;
using YourTurnToRoll.Core.Extensions;
using YourTurnToRoll.Core.Interfaces;
using YourTurnToRoll.Core.Interfaces.Creatures;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRoll.Core.Interfaces.TurnBehavior;
using YourTurnToRoll.Core.Registries;
using YourTurnToRoll.Services.Extensions;
using YourTurnToRollGodot;
using YourTurnToRollGodot.Extensions;
using YourTurnToRollGodot.Interfaces;

/// <summary>
///     Entry point for YourTurnToRoll
/// </summary>
public partial class Program : Node
{
    public override async void _Ready()
    {
        var serviceProvider = await Setup();
        await InitializeGame(serviceProvider);
    }

    /// <summary>
    ///     Begin the game.
    /// </summary>
    private async Task InitializeGame(ServiceProvider serviceProvider)
    {
        // Console.Clear();
        Console.Title = "YourTurnToRoll";
        Console.CursorVisible = false;
        Console.WriteLine("Setup Successful, Starting Game...");
        Console.WriteLine("Initializing Root Scene");
        await InitializeListeners();

        var game = serviceProvider.GetService<IGameService>();
        await game.StartGame();
    }

    private Task InitializeListeners()
    {
        var children = GetChildren();
        for (var i = 0; i < children.Count(); i++)
        {
            var child = children[i];
            if (child.Name == "Listeners")
            {
                var listeners = child.GetChildren();
                foreach (var listener in listeners)
                {
                    var l = listener as IListener;
                    l?.Listen();
                }
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>
    ///     Setup all necessary services.
    /// </summary>
    private async Task<ServiceProvider> Setup()
    {
        Console.WriteLine("Running Setup...");
        Console.WriteLine("Injecting Dependencies...");
        var services = await InjectDependencies();
        var serviceProvider = services.BuildServiceProvider();
        ServiceLocator.StoreServices(serviceProvider);
        Console.WriteLine("Services Stored in Locator...");
        await InitializeGameLogic(services, serviceProvider);
        RegistryInspector.PrintRegisteredFactories(serviceProvider);
        Console.WriteLine("Dependencies Injected...");

        return serviceProvider;
    }


    /// <summary>
    ///     IGameLogic contains an initialize method. It gets called here after injection.
    /// </summary>
    private Task InitializeGameLogic(ServiceCollection services, ServiceProvider serviceProvider)
    {
        var serviceCollection = services.ToList(); // Access the original collection
        var gameLogics = serviceCollection
            .Where(descriptor =>
                typeof(IGameLogic).IsAssignableFrom(descriptor.ServiceType)) // Find services implementing IGameLogic
            .Select(descriptor => serviceProvider.GetService(descriptor.ServiceType) as IGameLogic) // Resolve them
            .Where(instance => instance != null) // Filter out nulls
            .ToList();

        Console.WriteLine($"Total IGameLogic Implementations: {gameLogics.Count}");
        foreach (var logic in gameLogics)
        {
            Console.WriteLine($"Found: {logic.GetType().Name}");
            logic.Initialize();
        }

        return Task.CompletedTask;
    }

    /// <summary>
    ///     Inject all necessary dependencies.
    /// </summary>
    private Task<ServiceCollection> InjectDependencies()
    {
        var services = new ServiceCollection();
        services.GenerateRegistries(typeof(IClass), typeof(IBackground), typeof(ISpecies), typeof(ICampaign),
            typeof(IDiceSet), typeof(ICreature), typeof(IItem), typeof(IWeapon), typeof(IScene), typeof(ITile),
            typeof(ILocationModifier),
            typeof(ITurnBehavior),
            typeof(ILocation));
        services.AddSingleton<ISceneLoader, SceneLoader>();
        services.InjectFactories();
        services.InjectManagers();
        services.InjectServices();
        services.InjectListeners();
        return Task.FromResult(services);
    }
}