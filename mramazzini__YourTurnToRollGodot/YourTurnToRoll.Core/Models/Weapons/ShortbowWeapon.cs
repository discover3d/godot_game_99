using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Calcs;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRoll.Core.Models.Util;

namespace YourTurnToRoll.Core.Models.Weapons;

public class ShortbowWeapon(IDiceService diceService) : BaseWeapon(diceService)
{
    public override string Name => "Shortbow";
    public override string Description => "Shortbows are a weapon";
    public override RangedOrMelee RangedOrMelee => RangedOrMelee.Ranged;
    public override WeaponComplexity Complexity => WeaponComplexity.Simple;
    public override IAttack Attack { get; } = new Attack(1, DiceSideCount.D6, DamageType.Piercing);
    public override WeaponType Type => WeaponType.Shortbow;
}