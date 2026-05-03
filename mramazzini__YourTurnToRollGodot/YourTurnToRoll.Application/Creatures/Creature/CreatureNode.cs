using Godot;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRollGodot.Interfaces;
using YourTurnToRollGodot.Util.AI;
using YourTurnToRollGodot.Util.HitpointHandler;
using YourTurnToRollGodot.Util.Movement;

namespace YourTurnToRollGodot.Creatures.Creature;

[GlobalClass]
public partial class CreatureNode : AnimatedSprite2D, ICreatureNode
{
    public CreatureNode()
    {
        MovementLogic = InitDefaultMovementLogic(this);
        TurnResolver = InitDefaultTurnResolver(this);
        HitpointHandler = InitDefaultHitpointHandler(this);
        AddChild(MovementLogic);
        var eventBus = ServiceLocator.GetService<IEventBus>();
        eventBus.Listen<BeginCreatureMovedEvent>(OnCreatureMoved);
        eventBus.Listen<TurnBeganEvent>(OnTurnBegan);
        Play("idle");
    }


    public bool IsTakingTurn { get; set; } = false;
    [Export] public HitpointHandler HitpointHandler { get; set; }
    public ICreatureInstance CreatureInstance { get; set; }
    [Export] public MovementLogic MovementLogic { get; set; }
    [Export] public TurnResolver TurnResolver { get; set; }

    private void OnTurnBegan(TurnBeganEvent e)
    {
        if (e.CreatureId == CreatureInstance.Id) TurnResolver.OnTurnActive();
    }


    private static MovementLogic InitDefaultMovementLogic(CreatureNode node)
    {
        var movementLogic = new MovementLogic();
        movementLogic.Node = node;
        return movementLogic;
    }

    private static TurnResolver InitDefaultTurnResolver(CreatureNode node)
    {
        var turnResolver = new TurnResolver();
        turnResolver.Creature = node;
        return turnResolver;
    }

    private HitpointHandler InitDefaultHitpointHandler(CreatureNode creatureNode)
    {
        var hitpointHandler = new HitpointHandler();
        hitpointHandler.Node = creatureNode;
        return hitpointHandler;
    }

    private void OnCreatureMoved(BeginCreatureMovedEvent e)
    {
        if (e.CreatureId == CreatureInstance.Id) MovementLogic.MoveTo(new Vector2I(e.X, e.Y));
    }
}