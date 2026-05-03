using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Registry;

namespace YourTurnToRoll.Services.Manager;

public class SceneManager(IEventBus eventBus, IRegistry<SceneType, IScene> sceneRegistry):BaseManager, ISceneManager
{
    public IScene CurrentScene { get; private set; } = null!;
    
    public Task LoadScene(SceneType sceneType)
    {
        var menu = sceneRegistry.GetInstance(sceneType);
        CurrentScene = menu;
        var e = new SceneLoadedEvent()
        {
            Scene = CurrentScene
        };
        eventBus.Raise(e);
        return Task.CompletedTask;
    }

}