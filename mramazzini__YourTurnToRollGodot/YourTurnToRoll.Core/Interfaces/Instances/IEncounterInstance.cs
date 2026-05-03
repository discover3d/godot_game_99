using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Instances;

public interface IEncounterInstance : IInstance
{
    public Dictionary<CreatureType, int> Enemies { get; }
    public LocationType Location { get; }
    public LocationModifierType LocationModifier { get; }
}