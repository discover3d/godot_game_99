using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Instance;

public class EncounterPreviewInstance : BaseInstance, IEncounterPreviewInstance
{
    public Guid Id { get; } = Guid.NewGuid();
    public LocationType Location { get; set; }
    public LocationModifierType LocationModifier { get; set; }

    public string GetName()
    {
        return ToString();
    }

    public CampaignType CampaignType { get; set; }

    public void Initialize()
    {
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        return $"{LocationModifier} {Location}";
    }
}