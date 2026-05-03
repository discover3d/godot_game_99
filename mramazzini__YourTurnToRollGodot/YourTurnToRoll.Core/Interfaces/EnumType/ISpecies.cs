using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.EnumType;

[EnumType(typeof(SpeciesType))]
public interface ISpecies
{
    string Name { get; }
    string Description { get; }
    CreatureClassification Classification { get; }
    Size Size { get; }
    public Dictionary<Ability, int> AbilityBonuses { get; }
    int Speed { get; set; }
    SpeciesType Type { get; }
}