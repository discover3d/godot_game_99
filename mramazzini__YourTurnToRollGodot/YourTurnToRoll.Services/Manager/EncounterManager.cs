using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Registry;

namespace YourTurnToRoll.Services.Manager;

public class EncounterManager(
    IEncounterFactory encounterFactory,
    IEncounterPreviewFactory encounterPreviewFactory,
    IRegistry<CampaignType, ICampaign> campaignRegistry,
    IEventBus eventBus)
    : BaseManager, IEncounterManager
{
    private static readonly int EncountersToGenerate = 3;
    public IEncounterInstance CurrentEncounterInstance { get; private set; } = null!;
    public List<IEncounterPreviewInstance> EncounterPreviewInstances { get; private set; } = null!;

    public override void Initialize()
    {
        eventBus.Listen<EncounterStartedEvent>(OnEncounterStarted);
    }

    public Task InitializeEncounter(IEncounterPreviewInstance selectedEncounterPreviewInstance)
    {
        var encounter = encounterFactory.CreateFromEncounterPreview(selectedEncounterPreviewInstance);
        CurrentEncounterInstance = encounter;
        return Task.CompletedTask;
    }

    public Task GenerateEncounterPreviews(CampaignType campaignType)
    {
        var encounterPreviews = new List<IEncounterPreviewInstance>();
        var campaign = campaignRegistry.GetInstance(campaignType);
        for (var i = 0; i < EncountersToGenerate; i++)
            encounterPreviews.Add(encounterPreviewFactory.CreateFromCampaign(campaign));
        EncounterPreviewInstances = encounterPreviews;
        return Task.CompletedTask;
    }

    public void OnEncounterStarted(EncounterStartedEvent e)
    {
        throw new NotImplementedException();
    }
}