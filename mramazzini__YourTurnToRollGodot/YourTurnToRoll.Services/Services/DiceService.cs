using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Interfaces.Calcs;
using YourTurnToRoll.Core.Interfaces.Mappers;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRoll.Services.Services;

public class DiceService : BaseService, IDiceService
{
    private readonly Random _random = new();

    public int Roll(int sides)
    {
        return _random.Next(1, sides);
    }

    public int Roll(DiceSideCount diceSideCount)
    {
        return _random.Next(1, DiceMapper.GetNumSides(diceSideCount));
    }

    public int Roll(int amount, int sides)
    {
        var total = 0;
        for (var i = 0; i < amount; i++) total += Roll(sides);
        return total;
    }

    public int Roll(int amount, DiceSideCount diceSideCount)
    {
        var total = 0;
        for (var i = 0; i < amount; i++) total += Roll(diceSideCount);
        return total;
    }

    public Dictionary<DamageType, int> RollDamage(IAttack attack)
    {
        var damageResults = new Dictionary<DamageType, int>();

        foreach (var (diceCount, dice, type) in attack.DamageRolls)
        {
            var rollResult = Roll(diceCount, dice);
            if (!damageResults.TryAdd(type, rollResult))
                damageResults[type] += rollResult;
        }

        return damageResults;
    }
}