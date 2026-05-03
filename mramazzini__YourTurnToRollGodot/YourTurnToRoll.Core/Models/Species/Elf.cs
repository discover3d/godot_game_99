using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Species;

public class Elf : BaseSpecies
{
    public override CreatureClassification Classification { get; } = CreatureClassification.Humanoid;
    public override Size Size { get; } = Size.Small;

    public override Dictionary<Ability, int> AbilityBonuses { get; } = new()
    {
        {
            Ability.Dexterity, 2
        }
    };

    public override int Speed { get; set; } = 30;

    public override string Name { get; } = "Elf";
    public override string Description { get; } = "Elves are a Species in DND";
    public override SpeciesType Type { get; } = SpeciesType.Elf;
}