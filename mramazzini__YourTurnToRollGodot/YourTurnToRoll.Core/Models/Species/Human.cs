using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Species;

public class Human : BaseSpecies
{
    public override string Description { get; } = "Human's are a Species in DND";
    public override CreatureClassification Classification { get; } = CreatureClassification.Humanoid;
    public override SpeciesType Type { get; } = SpeciesType.Human;
    public override Size Size { get; } = Size.Medium;
    public override int Speed { get; set; } = 30;

    public override Dictionary<Ability, int> AbilityBonuses { get; } = new()
    {
        {
            Ability.Charisma, 1
        },
        {
            Ability.Dexterity, 1
        },
        {
            Ability.Intelligence, 1
        },
        {
            Ability.Strength, 1
        },
        {
            Ability.Wisdom, 1
        },
        {
            Ability.Constitution, 1
        }
    };

    public override string Name { get; } = "Human";
}