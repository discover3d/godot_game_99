using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRollGodot.Util.AI;
using YourTurnToRollGodot.Util.Movement;

namespace YourTurnToRollGodot.Interfaces;

public interface ICreatureNode
{
    ICreatureInstance CreatureInstance { get; set; }
    MovementLogic MovementLogic { get; set; }
    TurnResolver TurnResolver { get; set; }
}