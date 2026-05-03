using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Character;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Creatures.Character;

public class Character : BaseCreature, ICharacter
{
    public override required Dictionary<Ability, int> BaseAbilityScores { get; set; }
    public override required string Name { get; set; }
    public override CreatureType Type => CreatureType.Character;
    public override TurnBehaviorType TurnBehavior { get; set; } = TurnBehaviorType.Character;


    public override CreatureClassification GetCreatureClassification()
    {
        return Species.Classification;
    }

    public override int GetSpeed()
    {
        return Species.Speed;
    }

    public override Size GetSize()
    {
        return Species.Size;
    }

    public override double GetCombatRating()
    {
        throw new NotImplementedException();
    }

    public override int GetHitDieAmount()
    {
        throw new NotImplementedException();
    }

    public override int GetProficiencyBonus()
    {
        throw new NotImplementedException();
    }

    public override int GetMaxHitPoints()
    {
        throw new NotImplementedException();
    }

    public required ISpecies Species { get; set; }
    public required IBackground Background { get; set; }
    public List<IClass> Class { get; } = new();
}