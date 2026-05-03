using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Models.Location;

public class Village : BaseLocation
{
    public override string Name => "Village";
    public override LocationType Type => LocationType.Village;
}