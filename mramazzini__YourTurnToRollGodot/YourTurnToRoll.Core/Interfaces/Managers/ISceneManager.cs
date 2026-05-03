using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Managers;

public interface ISceneManager:IManager
{
    /// <summary>
    /// The current scene that is loaded.
    /// </summary>
    IScene  CurrentScene { get; }
    
    /// <summary>
    /// Retrieves the scene from registry and stores it in <c>CurrentScene</c>
    /// </summary>
    /// <param name="sceneType">The Scenetype from the registry</param>
    Task LoadScene(SceneType  sceneType);
    
}