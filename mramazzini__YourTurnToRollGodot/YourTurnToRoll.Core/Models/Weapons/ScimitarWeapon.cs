using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Calcs;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRoll.Core.Models.Util;

namespace YourTurnToRoll.Core.Models.Weapons;

public class ScimitarWeapon(IDiceService diceService) : BaseWeapon(diceService)
{
    public override string Name => "Scimitar";
    public override string Description => "Scimitars are a weapon";
    public override RangedOrMelee RangedOrMelee => RangedOrMelee.Melee;
    public override WeaponComplexity Complexity => WeaponComplexity.Simple;
    public override IAttack Attack { get; } = new Attack(1, DiceSideCount.D6, DamageType.Slashing);
    public override WeaponType Type => WeaponType.Scimitar;
}