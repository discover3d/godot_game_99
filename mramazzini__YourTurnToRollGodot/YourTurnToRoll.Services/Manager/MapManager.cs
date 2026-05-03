using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Managers;

namespace YourTurnToRoll.Services.Manager;

public class MapManager(ITileMapFactory tileMapFactory) : BaseManager, IMapManager
{
    public ITileMapInstance TileMap { get; private set; } = null!;

    public Task GenerateMap(IEncounterInstance encounterInstance, int seed)
    {
        var map = tileMapFactory.GenerateMapFromSeed(seed);
        TileMap = map;
        return Task.CompletedTask;
    }
}