using YourTurnToRoll.Core.Models.Util;

namespace YourTurnToRoll.Core.Interfaces.Calcs;

public interface IAttack
{
    public List<Damage> DamageRolls { get; }
    public string ToString();
}