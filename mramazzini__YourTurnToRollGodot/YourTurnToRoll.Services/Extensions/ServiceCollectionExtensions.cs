using Microsoft.Extensions.DependencyInjection;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRoll.Services.Factories;
using YourTurnToRoll.Services.Manager;
using YourTurnToRoll.Services.Services;

namespace YourTurnToRoll.Services.Extensions;

public static class ServiceCollectionExtensions
{
    public static void InjectServices(this IServiceCollection services)
    {
        services.AddSingleton<IDiceService, DiceService>()
            //EVENTBUS IS A SERVICE IG?
            .AddSingleton<IEventBus, EventBus>()
            .AddSingleton<ICharacterService, CharacterService>()
            .AddSingleton<IGameService, GameService>()
            .AddSingleton<ICombatService, CombatService>();
    }

    public static void InjectFactories(this IServiceCollection services)
    {
        services
            .AddSingleton<IEncounterFactory, EncounterFactory>()
            .AddSingleton<ICreatureFactory, CreatureFactory>()
            .AddSingleton<ICharacterPreviewFactory, CharacterPreviewFactory>()
            .AddSingleton<ITileFactory, TileFactory>()
            .AddSingleton<ITileMapFactory, TileMapFactory>()
            .AddSingleton<IEncounterPreviewFactory, EncounterPreviewFactory>();
    }

    public static void InjectManagers(this IServiceCollection services)
    {
        services
            .AddSingleton<IDiceSetManager, DiceSetManager>()
            .AddSingleton<ICampaignManager, CampaignManager>()
            .AddSingleton<IEncounterManager, EncounterManager>()
            .AddSingleton<ICreatureManager, CreatureManager>()
            .AddSingleton<ISceneManager, SceneManager>()
            .AddSingleton<IMapManager, MapManager>();
    }
}