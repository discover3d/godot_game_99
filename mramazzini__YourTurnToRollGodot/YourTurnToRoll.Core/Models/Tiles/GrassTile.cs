using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Tiles;

public class GrassTile : BaseTile
{
    public override TileType Type => TileType.Grass;
    public override string Name => "Grass";
}