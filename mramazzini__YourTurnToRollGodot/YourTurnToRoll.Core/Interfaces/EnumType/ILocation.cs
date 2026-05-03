using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.EnumType;

[EnumType(typeof(LocationType))]
public interface ILocation
{
    public string Name { get; }
    LocationType Type { get; }
}