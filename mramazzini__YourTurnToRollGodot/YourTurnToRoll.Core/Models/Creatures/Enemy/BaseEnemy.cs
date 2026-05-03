using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Mappers;

namespace YourTurnToRoll.Core.Models.Creatures.Enemy;

public abstract class BaseEnemy : BaseCreature
{
    protected virtual List<ItemType> Items { get; } = new();

    public override TurnBehaviorType TurnBehavior { get; set; } = TurnBehaviorType.Enemy;

    public override int GetProficiencyBonus()
    {
        var combatRating = GetCombatRating();
        if (combatRating <= 4) return 2;
        var mod = combatRating % 4;
        // ReSharper disable once PossibleLossOfFraction
        var prof = (int)Math.Floor(combatRating / 4) + 1;
        if (mod == 0) return prof;
        return prof + 1;
    }

    public override int GetSpeed()
    {
        return 30;
    }


    public override int GetMaxHitPoints()
    {
        var hitDie = SizeMapper.GetHitDieForSize(GetSize());
        var hitDieValue = DiceMapper.GetNumSides(hitDie);
        // ReSharper disable once PossibleLossOfFraction
        return (int)(Math.Floor(GetHitDieAmount() * (hitDieValue / 2 + 0.5)) +
                     GetAbilityModifier(Ability.Constitution) * GetHitDieAmount());
    }
}