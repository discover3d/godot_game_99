using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.EnumType;

[EnumType(typeof(LocationModifierType))]
public interface ILocationModifier
{
    string Name { get; }
    LocationModifierType Type { get; }
}