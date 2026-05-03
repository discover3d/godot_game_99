using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Instances;

public interface IEncounterPreviewInstance : IInstance
{
    public Guid Id { get; }
    public CampaignType CampaignType { get; set; }
    public LocationType Location { get; set; }
    public LocationModifierType LocationModifier { get; set; }
    public string GetName();
}