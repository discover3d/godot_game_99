using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Registry;

namespace YourTurnToRoll.Services.Factories.Base;

public abstract class BaseRegistryFactory<TEnum, TRegistry, TInstance>(IRegistry<TEnum, TRegistry> registry)
    :
        IRegistryFactory<TEnum, TRegistry, TInstance> where TInstance : IRegistryInstance<TRegistry>
    where TEnum : Enum
{
    public TInstance CreateFromRegistry(TEnum registryEnum)
    {
        var registryData = registry.GetInstance(registryEnum);
        var instance = CreateInstance();
        instance = ModifyBeforeInitialization(instance);
        instance.InitializeRegistry(registryData);
        instance.Initialize();
        return instance;
    }

    protected abstract TInstance CreateInstance();

    /// <summary>
    ///     Override this function to affect the instance before it calls Initialize()
    /// </summary>
    protected virtual TInstance ModifyBeforeInitialization(TInstance instance)
    {
        return instance;
    }
}