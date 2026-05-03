using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Creatures;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Factories;

public interface
    ICreatureFactory : IRegistryFactory<CreatureType, ICreature, ICreatureInstance>

{
    public Task<ICreatureInstance> CreateCharacter(ICharacterPreviewInstance preview);
}