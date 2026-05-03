using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Factories;

public interface IRegistryFactory<in TEnum, out TRegistry, out TInstance> : IFactory<TInstance>
    where TInstance : IRegistryInstance<TRegistry> where TEnum : Enum
{
    TInstance CreateFromRegistry(TEnum registryEnum);
}