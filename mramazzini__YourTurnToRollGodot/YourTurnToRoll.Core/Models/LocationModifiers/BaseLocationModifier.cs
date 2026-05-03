using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.LocationModifiers;

public abstract class BaseLocationModifier : ILocationModifier
{
    public abstract string Name { get; }
    public abstract LocationModifierType Type { get; }

    public override string ToString()
    {
        return Name;
    }
}