using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Instance;

public abstract class BaseRegistryInstance<T> : BaseInstance, IRegistryInstance<T>
{
    public T? Data { get; private set; }

    public void InitializeRegistry(T instanceData)
    {
        Data = instanceData;
    }
}