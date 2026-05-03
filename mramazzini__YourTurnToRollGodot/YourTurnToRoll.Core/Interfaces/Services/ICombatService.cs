using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Services;

public interface ICombatService
{
    /// <summary>
    ///     Returns the id of the current creature's turn in initiative
    /// </summary>
    public Guid? CurrentTurn { get; }

    /// <summary>
    ///     The Initiative Turn Order. Order from Greatest to least.
    /// </summary>
    public Dictionary<Guid, int> Initiative { get; }

    /// <summary>
    ///     Updates the initiative order
    ///     <returns>The next creatures id</returns>
    /// </summary>
    public Task<Guid> PopTurn();

    /// <summary>
    ///     Gets the creature currently active in initiative
    /// </summary>
    public ICreatureInstance? GetCreatureFromCurrentTurn();

    /// <summary>
    ///     Reads the encounter stored in EncounterManager and
    ///     generates instances of the enemies
    ///     and player characters using the CreatureManager.
    ///     Causes the map manager to store a new map given an encounter.
    /// </summary>
    public Task SetupCombat();

    /// <summary>
    ///     Throws Begin turn event for first creature in initiative.
    /// </summary>
    public Task BeginCombat();

    /// <returns>The creature instance of the given id.</returns>
    /// <param name="creatureId">An ID from the initiative order.</param>
    public ICreatureInstance? GetCreature(Guid creatureId);

    /// <returns>A List of all creature instances in initiative</returns>
    public List<ICreatureInstance> GetCreatures();

    public void MoveCreature(Guid creatureId, int x, int y);
    public void MoveCreatureTo(Guid creatureId, int x, int y);
}