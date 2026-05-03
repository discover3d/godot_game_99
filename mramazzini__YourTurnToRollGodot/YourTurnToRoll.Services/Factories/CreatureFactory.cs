using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Instance;
using YourTurnToRoll.Core.Interfaces.Creatures;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Registry;
using YourTurnToRoll.Core.Models.Creatures.Character;
using YourTurnToRoll.Services.Factories.Base;

namespace YourTurnToRoll.Services.Factories;

public class CreatureFactory(
    IRegistry<CreatureType, ICreature> creatureRegistry,
    IRegistry<SpeciesType, ISpecies> speciesRegistry,
    IRegistry<BackgroundType, IBackground> backgroundRegistry)
    : BaseRegistryFactory<CreatureType, ICreature, ICreatureInstance>(creatureRegistry),
        ICreatureFactory
{
    public Task<ICreatureInstance> CreateCharacter(ICharacterPreviewInstance preview)
    {
        var creature = CreateInstance();
        var scores = new Dictionary<Ability, int>();
        foreach (var ability in Enum.GetValues(typeof(Ability))) scores[(Ability)ability] = 10;
        var characterData = new Character
        {
            BaseAbilityScores = scores,
            Name = preview.Name,
            Species = speciesRegistry.GetInstance(preview.Species),
            Background = backgroundRegistry.GetInstance(preview.Background)
        };
        creature.InitializeRegistry(characterData);
        return Task.FromResult(creature);
    }
    // public ICreatureInstance<ICreature> CreateFromRegistry(EnemyType registryEnum)
    // {
    //     var enemyStats = enemyRegistry.GetInstance(registryEnum);
    //     
    //     var enemy = new CreatureInstance<ICreature>();
    //     enemy.Initialize(enemyStats);
    //     return enemy;
    // }

    // public ICreatureInstance<TCreature> CreateFromCreatureType<TCreature>(EnemyType creatureType)
    //     where TCreature : ICreature
    // {
    //     throw new NotImplementedException();
    // }
    // //
    // // public ICreatureInstance<TCreature> CreateCreature<TCreature>(EnemyType creatureType)
    // //     where TCreature : ICreature
    // // {
    // //   
    // // }
    //

    protected override ICreatureInstance CreateInstance()
    {
        return new CreatureInstance();
    }
}