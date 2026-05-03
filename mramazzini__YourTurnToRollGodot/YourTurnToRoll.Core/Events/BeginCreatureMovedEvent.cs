using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Events;

public class BeginCreatureMovedEvent : IEvent
{
    public Guid CreatureId { get; set; }
    public required int DeltaX { get; init; }
    public required int DeltaY { get; init; }
    public required int X { get; init; }
    public required int Y { get; init; }
}