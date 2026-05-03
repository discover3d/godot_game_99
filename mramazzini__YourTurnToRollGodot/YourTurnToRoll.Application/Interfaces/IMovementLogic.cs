using Godot;

namespace YourTurnToRollGodot.Interfaces;

public interface IMovementLogic
{
    void MoveTo(Vector2I destination);
}