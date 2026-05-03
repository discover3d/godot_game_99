using System;
using System.Collections.Generic;
using Godot;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;

namespace YourTurnToRollGodot.Components.Encounter.EncounterMap;

public partial class EncounterMap : TileMapLayer
{
    private Dictionary<TileType, List<Vector2I>> map = new();

    public override void _Ready()
    {
        map = GetTileRegistry();
        GenerateMap();
    }

    private void GenerateMap()
    {
        var mapManager = ServiceLocator.GetService<IMapManager>();

        var tileMap = mapManager.TileMap;
        foreach (var tile in tileMap.Tiles) AddTile(tile.Data.Type, tile.X, tile.Y);
    }

    private void AddTile(TileType t, int x, int y)
    {
        var randomIndex = Random.Shared.Next(0, map[t].Count);
        SetCell(new Vector2I(x, y), 0, map[t][randomIndex]);
    }

    private Dictionary<TileType, List<Vector2I>> GetTileRegistry()
    {
        var registry = new Dictionary<TileType, List<Vector2I>>();


        var tilesource = (TileSetAtlasSource)TileSet.GetSource(0);
        var count = tilesource.GetTilesCount();
        for (var k = 0; k < count; k++)
        {
            var coord = tilesource.GetTileId(k);
            var data = tilesource.GetTileData(coord, 0);
            var custom = (string)data.GetCustomData("TileName");
            if (string.IsNullOrEmpty(custom))
                Console.WriteLine($"TileName is null at atlas coords: {coord.ToString()}");
            else
                foreach (var tileType in Enum.GetValues<TileType>())
                    if (custom == Enum.GetName(tileType))
                    {
                        if (registry.ContainsKey(tileType)) registry[tileType].Add(coord);
                        else registry[tileType] = new List<Vector2I> { coord };
                    }
                    else
                    {
                        Console.WriteLine($"Tile not recognized at atlas coordinates: {coord.ToString()}");
                    }
        }

        return registry;
    }
}