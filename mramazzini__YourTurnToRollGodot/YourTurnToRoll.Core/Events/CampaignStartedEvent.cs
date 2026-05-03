using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Events;

public class CampaignStartedEvent : IEvent
{
    public required string Seed { get; set; }
}