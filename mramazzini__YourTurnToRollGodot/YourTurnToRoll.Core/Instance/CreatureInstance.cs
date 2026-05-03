using YourTurnToRoll.Core.Interfaces.Creatures;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Instance;

public sealed class CreatureInstance : BaseRegistryInstance<ICreature>, ICreatureInstance
{
    public Guid Id { get; private set; }
    public int TempHitPoints { get; private set; }
    public int X { get; set; } = 0;
    public int Y { get; set; } = 0;
    public int HitPoints { get; private set; }
    public bool IsAlive { get; set; } = true;

    public override void Initialize()
    {
        if (Data == null) throw new NullReferenceException("Data is null in CreatureInstance");

        HitPoints = Data.GetMaxHitPoints();
        IsAlive = true;
        Id = Guid.NewGuid();
    }

    public void TakeDamage(int damage)
    {
        if (TempHitPoints > 0)
        {
            TempHitPoints -= damage;
            if (TempHitPoints <= 0)
            {
                HitPoints += TempHitPoints;
                TempHitPoints = 0;
            }
        }

        if (HitPoints <= 0)
        {
            IsAlive = false;
            HitPoints = 0;
        }
    }


    public void Heal(int heal)
    {
        if (Data == null) throw new NullReferenceException("Data is null in CreatureInstance");
        var maxHitPoints = Data.GetMaxHitPoints();
        HitPoints += heal;
        if (HitPoints > maxHitPoints) HitPoints = maxHitPoints;
    }

    public void ApplyTempHitpoints(int amount)
    {
        TempHitPoints = amount;
    }

    public override string ToString()
    {
        return $"{Data?.Name ?? "Missing Creature Name"} : {HitPoints} HP";
    }
}