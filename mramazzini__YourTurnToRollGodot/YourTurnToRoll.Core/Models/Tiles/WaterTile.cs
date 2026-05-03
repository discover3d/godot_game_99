using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Tiles;

public class WaterTile : BaseTile
{
    public override TileType Type { get; } = TileType.Water;
    public override string Name { get; } = "Water";
}