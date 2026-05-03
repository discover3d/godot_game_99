using Godot;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRollGodot.Interfaces;

public interface ISceneController
{
    public Node LoadedScene { get; }
    void LoadScene<T>() where T : Node;
    void LoadScene(IScene sceneName);
}