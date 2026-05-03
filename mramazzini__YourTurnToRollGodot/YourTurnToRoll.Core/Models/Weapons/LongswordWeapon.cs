using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Calcs;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRoll.Core.Models.Util;

namespace YourTurnToRoll.Core.Models.Weapons;

public class LongswordWeapon(IDiceService diceService) : BaseWeapon(diceService)
{
    public override string Name => "Longsword";
    public override string Description => "Longsword's are a sword.";
    public override RangedOrMelee RangedOrMelee => RangedOrMelee.Melee;
    public override WeaponComplexity Complexity => WeaponComplexity.Martial;
    public override IAttack Attack => new Attack(1, DiceSideCount.D8, DamageType.Slashing);
    public override WeaponType Type => WeaponType.Longsword;
}