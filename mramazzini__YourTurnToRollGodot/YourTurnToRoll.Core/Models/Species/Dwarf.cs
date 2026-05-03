using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Species;

public class Dwarf : BaseSpecies
{
    public override string Description { get; } = "Dwarf";
    public override CreatureClassification Classification { get; } = CreatureClassification.Humanoid;
    public override Size Size { get; } = Size.Small;

    public override Dictionary<Ability, int> AbilityBonuses { get; } = new()
    {
        { Ability.Constitution, 2 }
    };

    public override string Name { get; } = "Dwarf";
    public override SpeciesType Type { get; } = SpeciesType.Dwarf;

    public override int Speed { get; set; } = 30;
}