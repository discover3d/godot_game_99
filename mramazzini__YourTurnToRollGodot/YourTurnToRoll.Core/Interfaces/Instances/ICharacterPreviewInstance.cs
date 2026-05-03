using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Instances;

public interface ICharacterPreviewInstance : IInstance
{
    Guid Id { get; }
    string Name { get; }
    SpeciesType Species { get; }
    BackgroundType Background { get; }
    Dictionary<Ability, int> Abilities { get; }
}