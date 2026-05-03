using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Calcs;

namespace YourTurnToRoll.Core.Interfaces.EnumType;

[EnumType(typeof(WeaponType))]
public interface IWeapon
{
    string Name { get; }
    string Description { get; }
    RangedOrMelee RangedOrMelee { get; }
    WeaponComplexity Complexity { get; }
    IAttack Attack { get; }
    WeaponType Type { get; }
}