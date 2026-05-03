using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Campaigns;

public class AquaticBlast : BaseCampaign
{
    public override string Name { get; set; } = "Aquatic Blast";
    public override string Description { get; set; } = "Aquatic Blast is a Campaign";
    public override CampaignType Type { get; set; } = CampaignType.AquaticBlast;

    protected override Dictionary<LocationType, int> InitializeLocationProbabilities()
    {
        return new Dictionary<LocationType, int>
        {
            { LocationType.Ruins, 1 },
            { LocationType.Village, 2 },
            { LocationType.Woods, 3 }
        };
    }
}