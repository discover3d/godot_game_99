using System;
using Godot;

namespace YourTurnToRollGodot.Util.Cameras;

public partial class MapCamera : Camera2D
{
    private bool IsDragging { get; set; }
    private int ZoomAmount { get; set; } = 1;

    public override void _Input(InputEvent e)
    {
        if (e is InputEventMouseButton ev)
        {
            //Dragging mouse button pressed logic
            if (ev.ButtonIndex == (MouseButton)1 && ev.IsPressed())
                IsDragging = true;
            else if (ev.ButtonIndex == (MouseButton)1 && !ev.IsPressed()) IsDragging = false;

            //zoom in logic
            if (ev.IsActionReleased("MWU")) Zoom = IncrementZoom();

            if (ev.IsActionPressed("MWD")) Zoom = DecrementZoom();
        }

        //Dragging logic
        if (e is InputEventMouseMotion motion)
            if (IsDragging)
                Position -= motion.Relative;
    }

    private Vector2 IncrementZoom()
    {
        ZoomAmount += 1;
        if (ZoomAmount > 10) ZoomAmount = 10;
        return new Vector2((float)Math.Sqrt(ZoomAmount), (float)Math.Sqrt(ZoomAmount));
    }

    private Vector2 DecrementZoom()
    {
        ZoomAmount -= 1;
        if (ZoomAmount < 1) ZoomAmount = 1;
        return new Vector2((float)Math.Sqrt(ZoomAmount), (float)Math.Sqrt(ZoomAmount));
    }
}