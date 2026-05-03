using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Instance;

public class EncounterInstance : BaseInstance, IEncounterInstance
{
    public LocationType Location { get; set; }
    public LocationModifierType LocationModifier { get; set; }
    public Dictionary<CreatureType, int> Enemies { get; set; } = new();
}