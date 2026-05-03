using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Instance;

public class CharacterPreviewInstance : BaseInstance, ICharacterPreviewInstance
{
    public required string Name { get; set; }
    public required Guid Id { get; init; }
    public required SpeciesType Species { get; init; }
    public required BackgroundType Background { get; init; }
    public required Dictionary<Ability, int> Abilities { get; init; }
}