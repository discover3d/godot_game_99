namespace YourTurnToRoll.Core.Interfaces.Instances;

/// <summary>
///     General Interface the represents an object with a lifetime, that has its internal stats defined by a registry.
/// </summary>
/// <typeparam name="T">
///     Type of the Registry Interface that will get stored in this instance.
/// </typeparam>
public interface IRegistryInstance<T> : IInstance
{
    /// <summary>
    ///     Readonly stats of the instance.
    /// </summary>
    T? Data { get; }

    /// <summary>
    ///     Stores the given registry data
    /// </summary>
    public void InitializeRegistry(T instanceData);
}