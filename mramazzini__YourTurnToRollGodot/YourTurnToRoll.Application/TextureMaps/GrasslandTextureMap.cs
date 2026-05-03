using System.Collections.Generic;
using Godot;

namespace YourTurnToRollGodot.TextureMaps;

public enum GrasslandTiles
{
    Grassland,
    GrasslandTreesLight,
    GrasslandTreesMedium,
    GrasslandTreesHeavy,
    Town,
    TownHall
}

public class GrasslandTextureMap : BaseTextureMap<GrasslandTiles>
{
    public override Dictionary<GrasslandTiles, List<Vector2I>> _map { get; set; } = new()
    {
        {
            GrasslandTiles.Grassland, new List<Vector2I>
            {
                new(0, 0),
                new(1, 0),
                new(2, 0),
                new(3, 0),
                new(4, 0),
                new(5, 0),
                new(6, 0),
                new(7, 0),
                new(8, 0),
                new(9, 0),
                new(10, 0),
                new(11, 0),
                new(12, 0),
                new(13, 0),
                new(14, 0),
                new(15, 0)
            }
        },
        {
            GrasslandTiles.GrasslandTreesHeavy, new List<Vector2I>
            {
                new(16, 0),
                new(17, 0)
            }
        },
        {
            GrasslandTiles.GrasslandTreesMedium, new List<Vector2I>
            {
                new(18, 0),
                new(19, 0)
            }
        },
        {
            GrasslandTiles.GrasslandTreesLight, new List<Vector2I>
            {
                new(20, 0),
                new(21, 0)
            }
        },
        {
            GrasslandTiles.Town, new List<Vector2I>
            {
                new(22, 0),
                new(23, 0),
                new(25, 0),
                new(26, 0),
                new(27, 0)
            }
        },
        {
            GrasslandTiles.TownHall, new List<Vector2I>
            {
                new(24, 0)
            }
        }
    };

    public override int AtlasID { get; set; } = 73;
}