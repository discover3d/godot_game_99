using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.EnumType;

[EnumType(typeof(CampaignType))]
public interface ICampaign
{
    public Dictionary<LocationType, int> LocationProbabilities { get; set; }
    public Dictionary<LocationModifierType, int> LocationModifierProbabilities { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public CampaignType Type { get; set; }
}