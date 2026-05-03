using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Location;

public abstract class BaseLocation : ILocation
{
    public abstract string Name { get; }
    public abstract LocationType Type { get; }
}