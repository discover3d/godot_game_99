using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Calcs;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRoll.Core.Models.Util;

namespace YourTurnToRoll.Core.Models.Weapons;

public class LongbowWeapon(IDiceService diceService) : BaseWeapon(diceService)
{
    public override string Name => "Longbow";
    public override string Description => "Longbows are a weapon";
    public override RangedOrMelee RangedOrMelee => RangedOrMelee.Ranged;
    public override WeaponComplexity Complexity => WeaponComplexity.Martial;
    public override IAttack Attack { get; } = new Attack(1, DiceSideCount.D8, DamageType.Piercing);
    public override WeaponType Type => WeaponType.Longbow;
}