using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRoll.Services.Services;

public class GameService(
    IEventBus eventBus,
    ISceneManager menuManager,
    ICreatureManager creatureManager,
    ICampaignManager campaignManager,
    IMapManager mapManager,
    IEncounterManager encounterManager)
    : BaseService, IGameService
{
    public async Task StartGame()
    {
        Console.WriteLine("Starting game...");

        await menuManager.LoadScene(SceneType.MainMenu);
        var e = new GameStartEvent();
        eventBus.Raise(e);
        Console.WriteLine("Game started.");
    }

    public async Task BeginCampaign()
    {
        Console.WriteLine("Starting campaign...");
        campaignManager.SetSeed(null);
        await creatureManager.GenerateCharacterPreviews(3);
        await menuManager.LoadScene(SceneType.CharacterSelector);
    }

    public async Task ResolveCharacterSelect(ICharacterPreviewInstance preview)
    {
        Console.WriteLine("Resolving character selection...");
        await creatureManager.DestroyCreatures();
        await creatureManager.GenerateCharacter(preview);
        if (campaignManager.Campaign != null)
            await encounterManager.GenerateEncounterPreviews(campaignManager.Campaign.Type);
        else await encounterManager.GenerateEncounterPreviews(0);
        await menuManager.LoadScene(SceneType.EncounterSelector);
    }

    public async Task ResolveEncounterSelect(IEncounterPreviewInstance preview)
    {
        await encounterManager.InitializeEncounter(preview);
        await mapManager.GenerateMap(encounterManager.CurrentEncounterInstance, campaignManager.Seed);
        await menuManager.LoadScene(SceneType.Encounter);
    }
}