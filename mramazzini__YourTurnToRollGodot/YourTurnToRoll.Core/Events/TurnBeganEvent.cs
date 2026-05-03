using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Events;

public class TurnBeganEvent : IEvent
{
    public required Guid CreatureId { get; init; }
}