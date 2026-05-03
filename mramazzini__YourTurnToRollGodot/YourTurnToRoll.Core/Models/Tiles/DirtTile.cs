using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Tiles;

public class DirtTile : BaseTile
{
    public override TileType Type { get; } = TileType.Dirt;
    public override string Name { get; } = "Dirt";
}