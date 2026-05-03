using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRoll.Services.Services;

public class CombatService(
    IEncounterManager encounterManager,
    ICreatureManager creatureManager,
    ICampaignManager campaignManager,
    IMapManager mapManager,
    IEventBus eventBus,
    IDiceService diceService) : ICombatService
{
    public Guid? CurrentTurn { get; private set; }
    public Dictionary<Guid, int> Initiative { get; private set; } = new();

    public Task<Guid> PopTurn()
    {
        var newInitiative = new Dictionary<Guid, int>();
        foreach (var creature in Initiative)
        {
            if (creature.Key == CurrentTurn) continue;
            newInitiative.Add(creature.Key, creature.Value);
        }

        newInitiative.Add(CurrentTurn.Value, Initiative[CurrentTurn.Value]);

        CurrentTurn = newInitiative.Keys.First();
        Initiative = newInitiative;

        var e = new TurnBeganEvent
        {
            CreatureId = CurrentTurn.Value
        };

        eventBus.Raise(e);

        return Task.FromResult(CurrentTurn.Value);
    }

    public ICreatureInstance? GetCreatureFromCurrentTurn()
    {
        if (CurrentTurn == null) return null;
        return GetCreature(CurrentTurn.Value);
    }

    public Task BeginCombat()
    {
        if (CurrentTurn == null) throw new Exception("You must call SetupCombat() before calling BeginCombat()");
        var turnEvent = new TurnBeganEvent
        {
            CreatureId = CurrentTurn.Value
        };

        eventBus.Raise(turnEvent);
        return Task.CompletedTask;
    }

    public Task SetupCombat()
    {
        var encounterData = encounterManager.CurrentEncounterInstance;
        var enemies = encounterData.Enemies;
        creatureManager.GenerateEnemies(enemies);
        var enemyInstances = creatureManager.Creatures;
        var initiative = RollInitiative(enemyInstances);
        Initiative = initiative;
        if (initiative.Count == 0) Console.WriteLine("No Creatures in Encounter");
        return Task.CompletedTask;
    }

    public ICreatureInstance? GetCreature(Guid creatureId)
    {
        return creatureManager.Creatures.FirstOrDefault(x => x.Id == creatureId);
    }

    public List<ICreatureInstance> GetCreatures()
    {
        return creatureManager.Creatures;
    }

    public void MoveCreature(Guid creatureId, int x, int y)
    {
        creatureManager.MoveCreature(creatureId, x, y);
    }

    public void MoveCreatureTo(Guid creatureId, int x, int y)
    {
        creatureManager.MoveCreatureTo(creatureId, x, y);
    }

    private Dictionary<Guid, int> RollInitiative(List<ICreatureInstance> creatures)
    {
        var initiative = new Dictionary<Guid, int>();
        foreach (var creature in creatures)
            if (creature.Data != null)
            {
                var res = diceService.Roll(1, DiceSideCount.D20) + creature.Data.GetInitiativeBonus();
                initiative.Add(creature.Id, res);
            }

        //sort by initiative roll
        var sortedInitiative = initiative.OrderByDescending(kvp => kvp.Value)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

        CurrentTurn = sortedInitiative.Keys.First();

        var initiativeRolled = new InitiativeRolledEvent
        {
            Initiative = sortedInitiative
        };

        eventBus.Raise(initiativeRolled);

        return sortedInitiative;
    }
}