using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Interfaces.Calcs;

namespace YourTurnToRoll.Core.Models.Util;

public class Attack : IAttack
{
    public Attack(Damage damage)
    {
        DamageRolls =
        [
            damage
        ];
    }

    public Attack(List<Damage> damageRolls)
    {
        DamageRolls = damageRolls;
    }

    public Attack(int rollAmounts, DiceSideCount sides, DamageType type)
    {
        var d = new Damage
        {
            DamageType = type,
            DiceCount = rollAmounts,
            Dice = sides
        };
        DamageRolls =
        [
            d
        ];
    }

    public List<Damage> DamageRolls { get; init; }

    public override string ToString()
    {
        var str = "";
        foreach (var roll in DamageRolls) str += $"{roll.DiceCount} {roll.Dice}\n";
        return str;
    }
}