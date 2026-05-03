using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.TurnBehavior;
using YourTurnToRoll.Core.Models.Actions;

namespace YourTurnToRoll.Core.Models.TurnBehavior;

public class EnemyTurnBehavior : ITurnBehavior
{
    public TurnBehaviorType Type { get; } = TurnBehaviorType.Enemy;

    public void ExecuteTurn(Queue<IAction> actionQueue)
    {
        actionQueue.Enqueue(new MoveAction(2, 2));
    }
}