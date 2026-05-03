using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.EnumType;

[EnumType(typeof(TileType))]
public interface ITile
{
    TileType Type { get; }
    string Name { get; }
}