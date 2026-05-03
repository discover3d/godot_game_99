using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Events;

public class UserMenuInputEvent : IEvent
{
    public required IAction Action { get; init; }
}