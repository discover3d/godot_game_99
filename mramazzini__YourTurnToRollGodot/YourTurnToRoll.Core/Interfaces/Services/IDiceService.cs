using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Interfaces.Calcs;

namespace YourTurnToRoll.Core.Interfaces.Services;

public interface IDiceService : IService
{
    int Roll(int sides);
    int Roll(DiceSideCount diceSideCount);
    int Roll(int amount, int sides);
    int Roll(int amount, DiceSideCount diceSideCount);

    Dictionary<DamageType, int> RollDamage(IAttack attack);
}