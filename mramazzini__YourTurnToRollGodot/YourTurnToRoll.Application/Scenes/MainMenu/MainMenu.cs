using Godot;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRollGodot.Scenes.MainMenu;

public partial class MainMenu : Control, IScene
{
    public string SceneName { get; } = "MainMenu";
    public SceneType Type { get; } = SceneType.MainMenu;
}