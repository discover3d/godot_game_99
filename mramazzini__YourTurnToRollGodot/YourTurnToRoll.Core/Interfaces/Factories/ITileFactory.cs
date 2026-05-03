using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Factories;

public interface ITileFactory : IRegistryFactory<TileType, ITile, ITileInstance>
{
    ITileInstance CreateFromName(string name);
}