using YourTurnToRoll.Core.Enums;
using CreatureType = YourTurnToRoll.Core.Enums.EnumType.CreatureType;

namespace YourTurnToRoll.Core.Models.Creatures.Enemy;

public class Worg : BaseEnemy
{
    public override CreatureType Type => CreatureType.Worg;

    public override Dictionary<Ability, int> BaseAbilityScores { get; set; } = new()
    {
        {
            Ability.Strength, 16
        },
        {
            Ability.Dexterity, 13
        },
        {
            Ability.Constitution, 13
        },
        {
            Ability.Intelligence, 7
        },
        {
            Ability.Wisdom, 11
        },
        {
            Ability.Charisma, 8
        }
    };

    public override string Name { get; set; } = "Worg";

    public override CreatureClassification GetCreatureClassification()
    {
        return CreatureClassification.Beast;
    }

    public override Size GetSize()
    {
        return Size.Medium;
    }

    public override double GetCombatRating()
    {
        return 0.5;
    }

    public override int GetHitDieAmount()
    {
        return 4;
    }
}