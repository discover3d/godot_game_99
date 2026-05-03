using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Creatures;

/// <summary>
///     Defines The stats of a Creature
/// </summary>
[EnumType(typeof(CreatureType))]
public interface ICreature
{
    string Name { get; }
    CreatureType Type { get; }
    TurnBehaviorType TurnBehavior { get; set; }
    CreatureClassification GetCreatureClassification();
    Size GetSize();
    double GetCombatRating();
    int GetHitDieAmount();
    List<ItemType> GetItems();
    public int GetAbilityScore(Ability ability);
    public int GetAbilityModifier(Ability ability);
    public int GetSkillScore(Skill skill);
    public int GetSavingThrowScore(Ability ability);
    public int GetProficiencyBonus();
    public int GetMaxHitPoints();
    public int GetInitiativeBonus();
    public int GetSpeed();
}