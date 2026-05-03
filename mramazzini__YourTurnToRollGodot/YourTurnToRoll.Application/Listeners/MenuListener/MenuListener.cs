using System;
using Godot;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRollGodot.Controller.SceneController;
using YourTurnToRollGodot.Interfaces;

namespace YourTurnToRollGodot.Listeners.MenuListener;

public partial class MenuListener : Node, IListener
{
    private IEventBus _eventBus;
    [Export] public SceneController SceneController { get; set; }

    public void Listen()
    {
        Console.WriteLine("Listening...");
        _eventBus = ServiceLocator.GetService<IEventBus>();
        _eventBus.Listen<SceneLoadedEvent>(OnMenuLoaded);
    }

    private void OnMenuLoaded(SceneLoadedEvent @event)
    {
        Console.WriteLine("New Scene Loaded, Updating UI...");
        SceneController.LoadScene(@event.Scene);
    }
}