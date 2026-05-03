using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Location;

public class Ruins : BaseLocation
{
    public override string Name => "Ruins";
    public override LocationType Type => LocationType.Ruins;
}