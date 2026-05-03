using System;
using Godot;
using YourTurnToRollGodot.Interfaces;

namespace YourTurnToRollGodot.Controller.HUDController;

public partial class HudController : Node, IHudController
{
    [Export] private Node HudRoot { get; set; }

    public Control LoadedScene { get; set; }

    public void LoadHudScene<T>() where T : Control
    {
        Console.WriteLine("New Scene Loaded, Updating UI...");
        if (LoadedScene != null)
            LoadedScene.QueueFree();

        var loader = ServiceLocator.GetService<ISceneLoader>();
        loader.LoadScene<T>();

        HudRoot.AddChild(LoadedScene);
        Console.WriteLine("UI Successfully Updated");
    }
}