using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Managers;

public interface ICampaignManager : IManager
{
    public ICampaign? Campaign { get; }
    public int Seed { get; set; }
    public void SetSeed(int? seed);
    public void SelectCampaign(CampaignType campaignType);
    protected void OnCampaignStarted(CampaignStartedEvent e);
}