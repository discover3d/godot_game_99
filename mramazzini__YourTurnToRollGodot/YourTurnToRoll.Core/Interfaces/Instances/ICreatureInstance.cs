using YourTurnToRoll.Core.Interfaces.Creatures;

namespace YourTurnToRoll.Core.Interfaces.Instances;

public interface ICreatureInstance : IRegistryInstance<ICreature>
{
    Guid Id { get; }
    public bool IsAlive { get; }
    public int HitPoints { get; }
    public int TempHitPoints { get; }
    public int X { get; set; }
    public int Y { get; set; }
    public void TakeDamage(int damage);
    public void Heal(int heal);
    public void ApplyTempHitpoints(int amount);
}