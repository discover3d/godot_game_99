using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Events;

public class FinishCreatureMovedEvent : IEvent
{
    public required Guid CreatureId { get; set; }
}