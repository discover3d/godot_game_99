using System;
using Godot;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Global;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Models.Actions;

namespace YourTurnToRollGodot.Components.Encounter.EncounterMap;

/// <summary>
///     This is the overlay for the map itself, and not the HUD. Handles Users hovering over tiles for data.
/// </summary>
public partial class MapOverlay : Control
{
    private readonly IEventBus _eventBus = ServiceLocator.GetService<IEventBus>();
    private IMapManager _mapManager;
    [Export] public Sprite2D Tracer { get; set; }

    public override void _Ready()
    {
        _mapManager = ServiceLocator.GetService<IMapManager>();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion)
        {
            var mousePos = (GetGlobalMousePosition() / Constants.TileSize).Floor();
            // Console.WriteLine($"Coordinates: {mousePos}");
            var tiles = _mapManager.TileMap.Tiles;
            foreach (var tile in tiles)
                if (tile.X == mousePos.X && tile.Y == mousePos.Y)
                    Tracer.GlobalPosition = mousePos * Constants.TileSize + Vector2.One * 8;
        }

        if (@event is InputEventMouseButton mouseButton)
        {
            var mousePos = (GetGlobalMousePosition() / Constants.TileSize).Floor();
            if (mouseButton.Pressed && mouseButton.ButtonIndex == MouseButton.Left)
            {
                var tiles = _mapManager.TileMap.Tiles;
                foreach (var tile in tiles)
                    if (tile.X == mousePos.X && tile.Y == mousePos.Y)
                    {
                        var e = new UserMenuInputEvent
                        {
                            Action = new MoveAction((int)mousePos.X, (int)mousePos.Y)
                        };
                        Console.WriteLine("throwing mouse click");
                        _eventBus.Raise(e);
                    }
            }
        }
    }
}