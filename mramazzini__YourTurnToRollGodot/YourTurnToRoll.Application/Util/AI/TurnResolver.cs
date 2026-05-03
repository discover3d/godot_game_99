using System;
using System.Collections.Generic;
using Godot;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Registry;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRoll.Core.Interfaces.TurnBehavior;
using YourTurnToRoll.Core.Models.Actions;
using YourTurnToRollGodot.Creatures.Creature;
using YourTurnToRollGodot.Interfaces;

namespace YourTurnToRollGodot.Util.AI;

[GlobalClass]
public partial class TurnResolver : Node, ITurnResolver
{
    private readonly Queue<IAction> _actionQueue = new();
    private readonly ICombatService _combatService = ServiceLocator.GetService<ICombatService>();
    private readonly IEventBus _eventBus = ServiceLocator.GetService<IEventBus>();

    private readonly IRegistry<TurnBehaviorType, ITurnBehavior> _turnBehaviorRegistry =
        ServiceLocator.GetService<IRegistry<TurnBehaviorType, ITurnBehavior>>();

    public CreatureNode Creature { get; set; }


    public void OnTurnActive()
    {
        Console.WriteLine($"Turn started for {Creature.CreatureInstance.Id}");
        Creature.IsTakingTurn = true;

        var behavior = Creature.CreatureInstance.Data.TurnBehavior;
        var instance = _turnBehaviorRegistry.GetInstance(behavior);
        instance.ExecuteTurn(_actionQueue);

        ProcessNextAction();
    }

    private void ProcessNextAction()
    {
        if (_actionQueue.Count == 0)
        {
            EndTurn();
            return;
        }

        var nextAction = _actionQueue.Dequeue();

        switch (nextAction)
        {
            case MoveAction move:
                Console.WriteLine($"Moving to ({move.TargetX}, {move.TargetY})");
                _eventBus.ListenOnce<FinishCreatureMovedEvent>(OnActionCompleted);
                _combatService.MoveCreatureTo(Creature.CreatureInstance.Id, move.TargetX, move.TargetY);
                break;
            case AwaitUserInputAction action:
                Console.WriteLine("Awaiting user input...");
                _eventBus.Listen<UserMenuInputEvent>(OnUserMenuInput);
                _eventBus.Raise(new OpenUserMenuEvent());
                break;
        }
    }

    private void OnUserMenuInput(UserMenuInputEvent obj)
    {
        Console.WriteLine("enqueued");
        _actionQueue.Enqueue(obj.Action);
        ProcessNextAction();
    }

    private void OnActionCompleted(IEvent evt)
    {
        if (evt is FinishCreatureMovedEvent moveEvt && moveEvt.CreatureId != Creature.CreatureInstance.Id)
            Console.WriteLine($"Caught Even for {moveEvt.CreatureId} but  it was {Creature.CreatureInstance.Id}");
        else
            Console.WriteLine($"Caught event  for {evt.GetType().Name}");
        // if (evt is AttackCompletedEvent attackEvt && attackEvt.CreatureId != Creature.CreatureInstance.Id)
        // return;

        Console.WriteLine($"Action completed: {evt.GetType().Name}");
        ProcessNextAction(); // Move to the next action in the queue
    }

    private void EndTurn()
    {
        Console.WriteLine($"Turn ended for {Creature.CreatureInstance.Id}.");
        Creature.IsTakingTurn = false;
        ServiceLocator.GetService<ICombatService>().PopTurn();
    }
}