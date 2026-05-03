using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Events;

public class InitiativeRolledEvent : IEvent
{
    public required Dictionary<Guid, int> Initiative { get; init; }
}