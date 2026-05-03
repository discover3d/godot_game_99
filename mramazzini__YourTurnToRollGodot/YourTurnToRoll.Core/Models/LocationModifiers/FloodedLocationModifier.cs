using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.LocationModifiers;

public class FloodedLocationModifier : BaseLocationModifier
{
    public override string Name => "Flooded";
    public override LocationModifierType Type => LocationModifierType.Flooded;
}