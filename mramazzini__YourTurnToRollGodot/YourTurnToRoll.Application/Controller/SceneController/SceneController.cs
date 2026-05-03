using System;
using Godot;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRollGodot.Interfaces;

namespace YourTurnToRollGodot.Controller.SceneController;

public partial class SceneController : Node, ISceneController
{
    private string _scenePath = "res://Scenes";
    [Export] private Node GameRoot { get; set; }
    public Node LoadedScene { get; private set; }

    public void LoadScene<T>() where T : Node
    {
        Console.WriteLine("New Scene Loaded, Updating UI...");
        if (LoadedScene != null)
            LoadedScene.QueueFree();

        var loader = ServiceLocator.GetService<ISceneLoader>();
        var scene = loader.LoadScene<T>();
        LoadedScene = scene;
        GameRoot.AddChild(LoadedScene);
        Console.WriteLine("UI Successfully Updated");
    }

    public void LoadScene(IScene scene)
    {
        Console.WriteLine("New Scene Loaded, Updating UI...");
        if (LoadedScene != null)
            LoadedScene.QueueFree();

        var s = GD.Load<PackedScene>($"{_scenePath}/{scene.SceneName}/{scene.SceneName}.tscn");
        LoadedScene = s.Instantiate();

        GameRoot.AddChild(LoadedScene);
        Console.WriteLine("UI Successfully Updated");
    }
}