using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Global;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Managers;

namespace YourTurnToRoll.Services.Manager;

public class CreatureManager(
    ICreatureFactory creatureFactory,
    ICharacterPreviewFactory previewFactory,
    IEventBus eventBus
)
    : BaseManager, ICreatureManager
{
    public List<ICharacterPreviewInstance> Previews { get; private set; } = new();
    public List<ICreatureInstance> Creatures { get; private set; } = new();
    public List<ICreatureInstance> Enemies { get; private set; } = new();
    public List<ICreatureInstance> Party { get; private set; } = new();

    public Task GenerateCharacterPreviews(int amount)
    {
        var instances = new List<ICharacterPreviewInstance>();
        for (var i = 0; i < amount; i++)
        {
            var instance = previewFactory.GenerateRandomCharacterPreview();
            instances.Add(instance);
        }

        Previews = instances;
        return Task.CompletedTask;
    }

    public async Task GenerateCharacter(ICharacterPreviewInstance instance)
    {
        var character = await creatureFactory.CreateCharacter(instance);
        Party.Add(character);
        Creatures.Add(character);
    }


    public Task DestroyCreatures()
    {
        Creatures.Clear();
        Party.Clear();
        Previews.Clear();
        return Task.CompletedTask;
    }

    public Task MoveCreature(Guid id, int x, int y)
    {
        var creature = Creatures.Find(instance => instance.Id == id);
        if (creature == null)
        {
            Console.WriteLine($"Creature {id} not found");
            return Task.CompletedTask;
        }

        creature.X += x;
        creature.Y += y;

        var e = new BeginCreatureMovedEvent
        {
            DeltaX = x,
            DeltaY = y,
            CreatureId = creature.Id,
            X = creature.X,
            Y = creature.Y
        };

        eventBus.Raise(e);

        return Task.CompletedTask;
    }

    public Task MoveCreatureTo(Guid id, int x, int y)
    {
        var creature = Creatures.Find(instance => instance.Id == id);
        if (creature == null)
        {
            Console.WriteLine($"Creature {id} not found");
            return Task.CompletedTask;
        }


        var e = new BeginCreatureMovedEvent
        {
            DeltaX = x - creature.X,
            DeltaY = y - creature.Y,
            CreatureId = creature.Id,
            X = x,
            Y = y
        };

        creature.X = x;
        creature.Y = y;

        eventBus.Raise(e);

        return Task.CompletedTask;
    }

    public Task GenerateEnemies(Dictionary<CreatureType, int> creatures)
    {
        var instances = Creatures;
        var enemies = Enemies;
        var characters = Party;
        foreach (var enemy in creatures)
            for (var i = 0; i < enemy.Value; i++)
            {
                var instance = creatureFactory.CreateFromRegistry(enemy.Key);
                var randomX = Random.Shared.Next(0, Constants.MapSizeX);
                var randomY = Random.Shared.Next(0, Constants.MapSizeY);
                instance.X = randomX;
                instance.Y = randomY;
                instances.Add(instance);
                if (instance.Data is { Type: CreatureType.Character }) characters.Add(instance);
                else enemies.Add(instance);
            }

        Creatures = instances;
        Enemies = enemies;
        Party = characters;
        return Task.CompletedTask;
    }
}