using Godot;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRollGodot.Creatures.Creature;
using YourTurnToRollGodot.Interfaces;

namespace YourTurnToRollGodot.Util.HitpointHandler;

[GlobalClass]
public partial class HitpointHandler : Node, IHitpointHandler
{
    [Export] public CreatureNode Node { get; set; }
    public ICreatureInstance Instance { get; set; }

    public void TakeHit(int amount)
    {
        Instance.TakeDamage(amount);
    }

    public void Heal(int amount)
    {
        Instance.Heal(amount);
    }

    public void ApplyTempHitpoints(int amount)
    {
        Instance.ApplyTempHitpoints(amount);
    }
}