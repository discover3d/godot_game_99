using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Location;

public class Woods : BaseLocation
{
    public override string Name => "Woods";
    public override LocationType Type => LocationType.Woods;
}