using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.LocationModifiers;

public class DivineLocationModifier : BaseLocationModifier
{
    public override string Name => "Divine";
    public override LocationModifierType Type => LocationModifierType.Divine;
}