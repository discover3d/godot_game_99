using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Species;

public abstract class BaseSpecies : ISpecies
{
    public abstract Size Size { get; }
    public abstract Dictionary<Ability, int> AbilityBonuses { get; }
    public abstract int Speed { get; set; }
    public abstract string Name { get; }
    public abstract string Description { get; }
    public abstract CreatureClassification Classification { get; }
    public abstract SpeciesType Type { get; }

    public override string ToString()
    {
        return Name;
    }
}