using Godot;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Global;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRollGodot.Interfaces;
using CreatureNode = YourTurnToRollGodot.Creatures.Creature.CreatureNode;

namespace YourTurnToRollGodot.Util.Movement;

[GlobalClass]
public sealed partial class MovementLogic : Node, IMovementLogic
{
    [Export] public CreatureNode Node { get; set; }
    private Vector2I? FinalDestination { get; set; }

    private IEventBus EventBus { get; } = ServiceLocator.GetService<IEventBus>();

    private Vector2I Offset { get; } = Vector2I.One * Constants.TileSize / 2;

    public void MoveTo(Vector2I destination)
    {
        FinalDestination = destination;
        Node.Play("walk");
    }

    private void Move(Vector2 velocity)
    {
        var pos = (Node.Position / Constants.TileSize).Floor();

        // Console.WriteLine($"Moving from {pos} to {FinalDestination}");
        HandleDirectionAnimation(velocity.Normalized());
        Node.Position += velocity;
    }

    private void HandleDirectionAnimation(Vector2 direction)
    {
        if (direction.X > 0) Node.FlipH = false;
        if (direction.X < 0) Node.FlipH = true;
    }

    public override void _Process(double delta)
    {
        if ((Node.Position + Offset).Round() == FinalDestination * Constants.TileSize || FinalDestination == null)
        {
            if (Node.Animation == "walk")
            {
                Node.Play("idle");
                var e = new FinishCreatureMovedEvent
                {
                    CreatureId = Node.CreatureInstance.Id
                };
                EventBus.Raise(e);
            }

            return;
        }

        var pos = (Vector2)FinalDestination * Constants.TileSize - Offset;

        var dir = Node.Position.DirectionTo(pos);
        var speed = 32 * (float)delta;
        Move(dir * speed);
    }
}