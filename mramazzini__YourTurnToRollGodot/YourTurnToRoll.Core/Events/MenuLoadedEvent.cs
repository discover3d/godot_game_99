using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Events;

public class SceneLoadedEvent:IEvent
{
    public required IScene  Scene;
}