using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRollGodot.Interfaces;

/// <summary>
///  Represents a class that listens to a given event. Will begin listening after DI
/// </summary>
public interface IListener
{
    void Listen();
}