using YourTurnToRoll.Core.Enums;
using CreatureType = YourTurnToRoll.Core.Enums.EnumType.CreatureType;

namespace YourTurnToRoll.Core.Models.Creatures.Enemy;

public class Bat : BaseEnemy
{
    public override string Name { get; set; } = "Bat";

    public override CreatureType Type => CreatureType.Bat;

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
        return 0;
    }

    public override int GetHitDieAmount()
    {
        return 1;
    }
}