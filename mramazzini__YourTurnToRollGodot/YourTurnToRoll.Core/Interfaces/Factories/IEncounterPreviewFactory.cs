using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Factories;

public interface IEncounterPreviewFactory : IFactory<IEncounterPreviewInstance>
{
    IEncounterPreviewInstance CreateFromCampaign(ICampaign campaign);
}