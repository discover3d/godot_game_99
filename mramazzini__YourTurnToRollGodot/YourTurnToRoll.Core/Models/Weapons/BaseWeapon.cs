using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Calcs;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRoll.Core.Models.Weapons;

public abstract class BaseWeapon(IDiceService diceService) : IWeapon
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public abstract RangedOrMelee RangedOrMelee { get; }
    public abstract WeaponComplexity Complexity { get; }
    public abstract IAttack Attack { get; }
    public abstract WeaponType Type { get; }

    public override string ToString()
    {
        return Name;
    }
}