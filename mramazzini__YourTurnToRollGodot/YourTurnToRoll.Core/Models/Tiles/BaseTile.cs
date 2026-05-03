using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Tiles;

public abstract class BaseTile : ITile
{
    public abstract TileType Type { get; }
    public abstract string Name { get; }

    public override string ToString()
    {
        return Name;
    }
}