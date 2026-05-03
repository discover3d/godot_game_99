namespace YourTurnToRoll.Core.Interfaces.Registry;

/// <summary>
///     Allows access to the injected singleton associated to a given Enum -> Interface combination.
/// </summary>
public interface IRegistry<in TEnum, out TInterface>
{
    public TInterface GetInstance(TEnum type);
}