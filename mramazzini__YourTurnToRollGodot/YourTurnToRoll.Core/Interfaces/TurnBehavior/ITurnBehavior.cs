using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Interfaces.TurnBehavior;

[EnumType(typeof(TurnBehaviorType))]
public interface ITurnBehavior
{
    TurnBehaviorType Type { get; }
    void ExecuteTurn(Queue<IAction> actionQueue);
}