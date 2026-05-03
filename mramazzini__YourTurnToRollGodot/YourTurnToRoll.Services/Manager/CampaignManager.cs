using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Registry;

namespace YourTurnToRoll.Services.Manager;

public class CampaignManager(IRegistry<CampaignType, ICampaign> campaignRegistry, IEventBus eventBus)
    : BaseManager, ICampaignManager
{
    public ICampaign? Campaign { get; private set; }
    public int Seed { get; set; }

    public override void Initialize()
    {
        eventBus.Listen<CampaignStartedEvent>(OnCampaignStarted);
    }


    public void SelectCampaign(CampaignType campaignType)
    {
        var c = campaignRegistry.GetInstance(campaignType);
        Campaign = c;
    }

    public void OnCampaignStarted(CampaignStartedEvent e)
    {
    }

    public void SetSeed(int? seed)
    {
        Seed = seed ?? Random.Shared.Next();
    }
}