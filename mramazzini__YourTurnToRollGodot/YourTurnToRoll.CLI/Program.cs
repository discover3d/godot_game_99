using Microsoft.Extensions.DependencyInjection;
using YourTurnToRoll.CLI.Menus;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Extensions;
using YourTurnToRoll.Core.Interfaces;
using YourTurnToRoll.Core.Interfaces.Creatures;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Registry;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRoll.Core.Registries;
using YourTurnToRoll.Services.Extensions;

namespace YourTurnToRoll.CLI;

internal static class Initialize
{
    private static void Main()
    {
        // Setup Dependency Injection
        var services = new ServiceCollection();

        services.GenerateRegistries(typeof(IClass), typeof(IBackground), typeof(ISpecies), typeof(ICampaign),
            typeof(IDiceSet), typeof(ICreature), typeof(IItem), typeof(IWeapon), typeof(IScene),
            typeof(ILocationModifier),
            typeof(ILocation));

        services.InjectServices();

        var serviceProvider = services.BuildServiceProvider();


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


        var characterService = serviceProvider.GetService<ICharacterService>();
        var diceSetManager = serviceProvider.GetService<IDiceSetManager>();
        var gameStateManager = serviceProvider.GetService<IGameStateService>();
        RegistryInspector.PrintRegisteredFactories(serviceProvider);

        var menuFactory = serviceProvider.GetService<IRegistry<MenuType, IScene>>();
        var mainMenu = menuFactory.GetInstance(MenuType.MainMenu);
        var state = mainMenu.Display();
        while (true)
        {
            if (state == MenuType.Quit) Environment.Exit(0);
            var key = state;
            var menu = menuFactory.GetInstance(key);
            state = menu.Display();
        }
    }
}