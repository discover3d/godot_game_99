using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using CreatureType = YourTurnToRoll.Core.Enums.EnumType.CreatureType;

namespace YourTurnToRoll.Core.Models.Creatures.Enemy;

public class Goblin : BaseEnemy
{
    public override string Name { get; set; } = "Goblin";

    protected override List<ItemType> Items { get; } =
    [
        ItemType.Shortbow,
        ItemType.Scimitar
    ];

    public override CreatureType Type => CreatureType.Goblin;

    public override Dictionary<Ability, int> BaseAbilityScores { get; set; } = new()
    {
        {
            Ability.Strength, 8
        },
        {
            Ability.Dexterity, 14
        },
        {
            Ability.Constitution, 10
        },
        {
            Ability.Intelligence, 10
        },
        {
            Ability.Wisdom, 8
        },
        {
            Ability.Charisma, 8
        }
    };

    public override CreatureClassification GetCreatureClassification()
    {
        return CreatureClassification.Humanoid;
    }

    public override Size GetSize()
    {
        return Size.Small;
    }

    public override double GetCombatRating()
    {
        return 0.25;
    }

    public override int GetHitDieAmount()
    {
        return 2;
    }
}