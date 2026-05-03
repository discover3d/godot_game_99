using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Services;

public class EventBus : IEventBus
{
    private readonly Dictionary<Type, Delegate> _eventListeners = new();
    private readonly Dictionary<Type, Delegate> _eventListenersOnce = new();

    public void Listen<T>(Action<T> callback) where T : IEvent
    {
        var eventType = typeof(T);

        if (!_eventListeners.TryAdd(eventType, callback))
            _eventListeners[eventType] = Delegate.Combine(_eventListeners[eventType], callback);
    }

    public void ListenOnce<T>(Action<T> callback) where T : IEvent
    {
        var eventType = typeof(T);

        if (!_eventListenersOnce.TryAdd(eventType, callback))
            _eventListenersOnce[eventType] = Delegate.Combine(_eventListenersOnce[eventType], callback);
    }

    public void Raise<T>(T eventData) where T : IEvent
    {
        Console.WriteLine($"Raised Event for {eventData.GetType().Name}");
        var eventType = typeof(T);

        var foundNormal = false;
        var foundOnce = false;
        if (_eventListeners.TryGetValue(eventType, out var listeners))
        {
            if (listeners is Action<T> typedListeners)
            {
                Console.WriteLine($"Invoking {eventType.Name}");
                typedListeners.Invoke(eventData);
                foundNormal = true;
            }
            else
            {
                throw new InvalidOperationException($"Event {eventType} could not find any registered listeners.");
            }
        }

        if (_eventListenersOnce.TryGetValue(eventType, out var listenersOnce))
        {
            if (listenersOnce is Action<T> typedListenersOnce)
            {
                var duplicates = listenersOnce.GetInvocationList();
                Console.WriteLine($"Clearing {eventType} listeners");
                _eventListenersOnce.Remove(eventType);
                Console.WriteLine($"Invoking {eventType.Name}");
                foreach (var duplicate in duplicates)
                    duplicate.DynamicInvoke(eventData);
                foundOnce = true;
            }
            else
            {
                throw new InvalidOperationException($"Event {eventType} could not find any registered listeners.");
            }
        }

        if (foundNormal || foundOnce) return;

        Console.WriteLine($"No Event listeners found for {eventType}");
    }

    public void RemoveListener<T>(Action<T> callback) where T : IEvent
    {
        var eventType = typeof(T);

        if (!_eventListeners.TryGetValue(eventType, out var listeners)) return;

        var updatedListeners = Delegate.Remove(listeners, callback);
        if (updatedListeners == null)
            _eventListeners.Remove(eventType);
        else
            _eventListeners[eventType] = updatedListeners;
    }
}