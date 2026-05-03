using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Instance;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Registry;
using YourTurnToRoll.Services.Factories.Base;

namespace YourTurnToRoll.Services.Factories;

public class TileFactory(IRegistry<TileType, ITile> tileRegistry)
    : BaseRegistryFactory<TileType, ITile, ITileInstance>(tileRegistry), ITileFactory
{
    private readonly IRegistry<TileType, ITile> _tileRegistry = tileRegistry;
    private readonly Dictionary<string, TileType> _tileTypes = GenerateTileNames();

    public ITileInstance CreateFromName(string name)
    {
        var instance = CreateInstance();
        var success = _tileTypes.TryGetValue(name, out var tile);
        if (!success) throw new ArgumentException($"{name} is not a valid tile type");
        var data = _tileRegistry.GetInstance(tile);
        instance.InitializeRegistry(data);
        return instance;
    }

    private static Dictionary<string, TileType> GenerateTileNames()
    {
        var names = Enum.GetNames(typeof(TileType));
        return names.ToDictionary(name => name, name => (TileType)Enum.Parse(typeof(TileType), name));
    }

    protected override ITileInstance CreateInstance()
    {
        return new TileInstance();
    }
}