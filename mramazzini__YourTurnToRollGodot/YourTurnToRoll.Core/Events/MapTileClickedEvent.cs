using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Events;

public class MapTileClickedEvent : IEvent
{
    public required int X { get; set; }
    public required int Y { get; set; }
}