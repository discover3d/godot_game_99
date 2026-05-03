using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Instance;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Services.Factories.Base;

namespace YourTurnToRoll.Services.Factories;

public class EncounterFactory :IEncounterFactory
{
    public IEncounterInstance CreateFromEncounterPreview(IEncounterPreviewInstance previewInstance)
    {
        var encounter = new EncounterInstance
        {
            Location = previewInstance.Location,
            LocationModifier = previewInstance.LocationModifier,
            Enemies = new Dictionary<CreatureType, int> { { CreatureType.Goblin, 2 }, { CreatureType.Bat, 1 } }
        };
        return encounter;
    }
}