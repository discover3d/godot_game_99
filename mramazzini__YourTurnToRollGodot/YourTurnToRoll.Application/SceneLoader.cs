using System;
using System.Reflection;
using Godot;
using YourTurnToRollGodot.Interfaces;

namespace YourTurnToRollGodot;

public class SceneLoader : ISceneLoader
{
    public PackedScene LocateScene<T>() where T : Node
    {
        ScriptPathAttribute attribute = null!;
        try
        {
            attribute = typeof(T).GetCustomAttribute<ScriptPathAttribute>(false);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        var path = attribute?.Path;
        var s = GD.Load<PackedScene>(path.Replace(".cs", ".tscn"));
        return s;
    }

    public T LoadScene<T>() where T : Node
    {
        var scene = LocateScene<T>();
        return (T)scene.Instantiate();
    }

    public T LoadSceneFromType<T>(Type type) where T : Node
    {
        var method = typeof(ISceneLoader).GetMethod("LoadScene");
        var genericMethod = method.MakeGenericMethod(type);
        return (T)genericMethod.Invoke(this, null);
    }
}