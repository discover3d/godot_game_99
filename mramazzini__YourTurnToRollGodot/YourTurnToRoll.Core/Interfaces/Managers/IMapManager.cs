using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Managers;

public interface IMapManager : IManager
{
    /// <summary>
    ///     The currentely loaded map
    /// </summary>
    ITileMapInstance TileMap { get; }

    /// <summary>
    ///     Generates a map given an encounter and stores it.
    /// </summary>
    Task GenerateMap(IEncounterInstance encounterInstance, int seed);
}