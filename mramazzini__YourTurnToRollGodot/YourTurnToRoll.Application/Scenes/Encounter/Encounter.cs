using System;
using System.Linq;
using Godot;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Global;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRollGodot.Attribute;
using YourTurnToRollGodot.Interfaces;
using Bat = YourTurnToRollGodot.Creatures.Bat.Bat;

namespace YourTurnToRollGodot.Scenes.Encounter;

public partial class Encounter : Node2D, IScene
{
    [Export] public TileMapLayer EncounterMap { get; set; }
    private ICombatService CombatService { get; set; }
    private ICreatureManager CreatureManager { get; set; }
    public string SceneName { get; } = "Encounter";
    public SceneType Type { get; } = SceneType.Encounter;

    public override async void _Ready()
    {
        try
        {
            Console.WriteLine("Starting Combat!");
            CombatService = ServiceLocator.GetService<ICombatService>();
            await CombatService.SetupCombat();
            CreatureManager = ServiceLocator.GetService<ICreatureManager>();
            foreach (var creature in CreatureManager.Creatures) AddCreature(creature);
            await CombatService.BeginCombat();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }


    private void AddCreature(ICreatureInstance creatureInstance)
    {
        var loader = ServiceLocator.GetService<ISceneLoader>();

        var type = creatureInstance.Data.Type;

        var creatureClass = FindCreatureClass(type);
        var creature = loader.LoadSceneFromType<Node2D>(creatureClass);

        if (creature is ICreatureNode enemy)
        {
            enemy.CreatureInstance = creatureInstance;
            creature.GlobalPosition =
                new Vector2(creatureInstance.X, creatureInstance.Y) * Constants.TileSize - Vector2.One * 8;
        }

        AddChild(creature);
    }

    private Type FindCreatureClass(CreatureType type)
    {
        var enemyClasses = typeof(Bat).Assembly.GetTypes() // Get all types in the same assembly
            .Where(t => t.IsClass && !t.IsAbstract && typeof(ICreatureNode).IsAssignableFrom(t));

        foreach (var enemyClass in enemyClasses)
        {
            var attribute =
                (CreatureTypeAttribute)System.Attribute.GetCustomAttribute(enemyClass, typeof(CreatureTypeAttribute));
            if (attribute != null && attribute.Type == type) return enemyClass;
        }

        return null;
    }
}