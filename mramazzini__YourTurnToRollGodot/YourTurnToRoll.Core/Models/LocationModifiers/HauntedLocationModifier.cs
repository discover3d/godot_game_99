using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.LocationModifiers;

public class HauntedLocationModifier : BaseLocationModifier
{
    public override string Name => "Haunted";
    public override LocationModifierType Type => LocationModifierType.Haunted;
}