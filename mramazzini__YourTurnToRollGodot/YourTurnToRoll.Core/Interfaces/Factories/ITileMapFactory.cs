using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Factories;

public interface ITileMapFactory : IFactory<ITileMapInstance>
{
    ITileMapInstance GenerateRandomMap();
    ITileMapInstance GenerateMapFromSeed(int seed);
}