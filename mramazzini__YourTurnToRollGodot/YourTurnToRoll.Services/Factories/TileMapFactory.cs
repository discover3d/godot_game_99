using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Global;
using YourTurnToRoll.Core.Instance;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Services.Factories;

public class TileMapFactory(ITileFactory tileFactory) : ITileMapFactory
{
    public ITileMapInstance GenerateRandomMap()
    {
        var seed = Random.Shared.Next(0, int.MaxValue);
        return GenerateMapFromSeed(seed);
    }

    public ITileMapInstance GenerateMapFromSeed(int seed)
    {
        var tiles = new List<ITileInstance>();
        var noise = new FastNoiseLite();
        noise.SetSeed(seed);

        var mapSize = Constants.MapSizeY;
        var swap = false;
        for (var i = 0; i < Constants.MapSizeX; i++)
        {
            swap = !swap;

            for (var j = 0; j < Constants.MapSizeY; j++)
            {
                TileType name = default;
                var noiseVal = noise.GetNoise(i, j);

                if (noiseVal < 0.01) name = TileType.Grass;
                else if (noiseVal < 0.5 && noiseVal >= 0.01) name = TileType.Dirt;
                else if (noiseVal >= 0.5) name = TileType.Water;

                var tile = tileFactory.CreateFromRegistry(name);
                tile.X = i;
                tile.Y = j;
                tiles.Add(tile);
            }
        }

        Console.WriteLine(mapSize);


        var map = new TileMapInstance
        {
            Tiles = tiles
        };
        return map;
    }
}