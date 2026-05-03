using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Creatures;
using YourTurnToRoll.Core.Interfaces.Mappers;

// ReSharper disable MemberCanBePrivate.Global

namespace YourTurnToRoll.Core.Models.Creatures;

public abstract class BaseCreature : ICreature
{
    public abstract Dictionary<Ability, int> BaseAbilityScores { get; set; }

    protected virtual List<Skill> SkillProficiencies { get; } = new();
    protected virtual List<Ability> SavingThrowProficiencies { get; } = new();
    public abstract CreatureType Type { get; }
    public abstract TurnBehaviorType TurnBehavior { get; set; }
    public abstract CreatureClassification GetCreatureClassification();
    public abstract int GetSpeed();

    public abstract Size GetSize();
    public abstract double GetCombatRating();

    public abstract int GetHitDieAmount();

    public virtual List<ItemType> GetItems()
    {
        return new List<ItemType>();
    }

    public abstract string Name { get; set; }


    public virtual int GetAbilityScore(Ability ability)
    {
        return BaseAbilityScores.GetValueOrDefault(ability, 0);
    }

    public int GetAbilityModifier(Ability ability)
    {
        var score = GetAbilityScore(ability);
        // ReSharper disable once PossibleLossOfFraction
        return (int)Math.Floor((decimal)((score - 10) / 2));
    }

    public virtual int GetSkillScore(Skill skill)
    {
        var ability = SkillMapper.GetAbilityForSkill(skill);
        var isProficient = SkillProficiencies.Contains(skill);
        var modifier = GetAbilityModifier(ability);
        var profBonus = GetProficiencyBonus();

        return isProficient ? modifier + profBonus : modifier;
    }

    public virtual int GetSavingThrowScore(Ability ability)
    {
        var modifier = GetAbilityModifier(ability);
        var isProficient = SavingThrowProficiencies.Contains(ability);
        var profBonus = GetProficiencyBonus();
        return isProficient ? modifier + profBonus : modifier;
    }

    public abstract int GetProficiencyBonus();
    public abstract int GetMaxHitPoints();

    public virtual int GetInitiativeBonus()
    {
        return GetAbilityModifier(Ability.Dexterity);
    }

    public override string ToString()
    {
        return Name;
    }
}