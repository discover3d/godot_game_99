using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Factories;

public interface IFactory<out TInstance> where TInstance : IInstance
{
}