namespace YourTurnToRoll.Core.Interfaces.Events;

/// <summary>
///     Logic handler for all events. Can be used to register an action to listen for a specific event, or trigger an
///     event, which calls all registered actions.
/// </summary>
public interface IEventBus
{
    /// <summary>
    ///     Will attempt to call the action passed through in <c>callback</c>  whenever <c>eventType</c>
    ///     is raised.
    /// </summary>
    public void Listen<T>(Action<T> callback) where T : IEvent;

    /// <summary>
    ///     Will attempt to call the action passed through in <c>callback</c> whenever <c>eventType</c> is raised. Will
    ///     unsubscribe after the action is called.
    /// </summary>
    public void ListenOnce<T>(Action<T> callback) where T : IEvent;

    /// <summary>
    ///     Will call all actions registered with <c>Listen</c> on this <c>EventType</c>
    /// </summary>
    public void Raise<T>(T eventData) where T : IEvent;

    /// <summary>
    ///     Will remove the given action from being called when <c>Raise</c> is invoked with the given <c>EventType</c>
    /// </summary>
    public void RemoveListener<T>(Action<T> callback) where T : IEvent;
}