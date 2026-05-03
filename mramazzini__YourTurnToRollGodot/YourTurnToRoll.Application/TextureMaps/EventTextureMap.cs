using System.Collections.Generic;
using Godot;

namespace YourTurnToRollGodot.TextureMaps;

public enum EventTiles
{
    Geyser,
    Demon,
    Angel,
    Abomination,
    FloatingIsland,
    Castle,
    Camp,
    Inferno,
    Smoke
}

public class EventTextureMap : BaseTextureMap<EventTiles>
{
    public override Dictionary<EventTiles, List<Vector2I>> _map { get; set; } = new()
    {
        [EventTiles.Geyser] = new List<Vector2I>
        {
            new(0, 0),
            new(1, 0),
            new(2, 0),
            new(3, 0),
            new(4, 0),
            new(5, 0)
        },
        [EventTiles.Demon] = new List<Vector2I>
        {
            new(6, 0)
        },
        [EventTiles.Angel] = new List<Vector2I>
        {
            new(7, 0),
            new(8, 0)
        },
        [EventTiles.Abomination] = new List<Vector2I>
        {
            new(9, 0),
            new(10, 0)
        },
        [EventTiles.FloatingIsland] = new List<Vector2I>
        {
            new(11, 0)
        },
        [EventTiles.Castle] = new List<Vector2I>
        {
            new(12, 0)
        },
        [EventTiles.Camp] = new List<Vector2I>
        {
            new(13, 0),
            new(14, 0)
        },
        [EventTiles.Inferno] = new List<Vector2I>
        {
            new(15, 0),
            new(16, 0),
            new(17, 0)
        },
        [EventTiles.Smoke] = new List<Vector2I>
        {
            new(18, 0),
            new(19, 0),
            new(20, 0)
        }
    };

    public override int AtlasID { get; set; } = 21;
}