using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.TurnBehavior;
using YourTurnToRoll.Core.Models.Actions;

namespace YourTurnToRoll.Core.Models.TurnBehavior;

public class CharacterTurnBehavior(IEventBus eventbus) : ITurnBehavior
{
    public TurnBehaviorType Type { get; } = TurnBehaviorType.Character;

    public void ExecuteTurn(Queue<IAction> actionQueue)
    {
        actionQueue.Enqueue(new AwaitUserInputAction());
    }
}