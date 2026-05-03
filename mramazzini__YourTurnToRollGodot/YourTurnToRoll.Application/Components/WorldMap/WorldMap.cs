using System;
using Godot;
using YourTurnToRollGodot.TextureMaps;

namespace YourTurnToRollGodot.Components.WorldMap;

public partial class WorldMap : Node2D
{
    private readonly FastNoiseLite _eventNoise = new();
    private readonly EventTextureMap _eventTextureMap = new();
    private readonly GrasslandTextureMap _grasslandTextureMap = new();

    private readonly FastNoiseLite _tileNoise = new();
    [Export] private TileMapLayer _eventLayer = null!;
    [Export] private Button _recalcButton = null!;

    [Export] private TileMapLayer _tileLayer = null!;

    public override void _Ready()
    {
        GenerateMap();
        _recalcButton.Pressed += GenerateMap;
    }

    private void GenerateMap()
    {
        ClearTiles();
        _tileNoise.SetSeed(Random.Shared.Next());
        _tileNoise.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
        _tileNoise.SetFrequency(0.2f);

        _eventNoise.SetSeed(Random.Shared.Next());
        _eventNoise.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
        _eventNoise.SetFrequency(0.1f);

        for (var x = 0; x < 100; x++)
        for (var y = 0; y < 100; y++)
        {
            var n = _tileNoise.GetNoise(x, y);
            var tileType = CalcTile(n);
            var texture = GetTexture(tileType);
            AddTile(texture, x, y);

            if (tileType == GrasslandTiles.Grassland)
            {
                var evnt = CalcEvent(n);
                if (evnt == null) continue;
                var etexture = GetTexture((EventTiles)evnt);
                AddEventTile(etexture, x, y);
            }
        }
    }

    private void ClearTiles()
    {
        _tileLayer.Clear();
        _eventLayer.Clear();
    }

    private EventTiles? CalcEvent(float noise)
    {
        if (noise < -0.2) return null;

        var frequency = 0.9;
        if (Random.Shared.NextDouble() < frequency) return null;

        var random = Random.Shared.Next(0, Enum.GetValues(typeof(EventTiles)).Length);
        return (EventTiles)random;
    }

    private GrasslandTiles CalcTile(float noise)
    {
        var tile = GrasslandTiles.Grassland; // Default (failsafe)

        if (noise < -0.8f)
            tile = GrasslandTiles.TownHall;
        else if (noise < -0.6f)
            tile = GrasslandTiles.Town;
        else if (noise >= -0.4f && noise <= 0.02f)
            tile = GrasslandTiles.Grassland;
        else if (noise > 0.02f && noise <= 0.1f)
            tile = GrasslandTiles.GrasslandTreesLight;
        else if (noise > 0.1f && noise <= 0.4f)
            tile = GrasslandTiles.GrasslandTreesMedium;
        else if (noise > 0.4f) tile = GrasslandTiles.GrasslandTreesHeavy;

        return tile;
    }

    private Vector2I GetTexture(GrasslandTiles tile)
    {
        var tiles = _grasslandTextureMap.GetTextures(tile);
        var randomIndex = Random.Shared.Next(0, tiles.Count);
        return tiles[randomIndex];
    }

    private Vector2I GetTexture(EventTiles tile)
    {
        var tiles = _eventTextureMap.GetTextures(tile);
        var randomIndex = Random.Shared.Next(0, tiles.Count);
        return tiles[randomIndex];
    }


    private void AddTile(Vector2I coords, int x, int y)
    {
        _tileLayer.SetCell(new Vector2I(x, y), _grasslandTextureMap.AtlasID, coords);
    }

    private void AddEventTile(Vector2I coords, int x, int y)
    {
        _eventLayer.SetCell(new Vector2I(x, y), _eventTextureMap.AtlasID, coords);
    }
}