using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Instances;

public interface ITileInstance : IRegistryInstance<ITile>
{
    public int X { get; set; }
    public int Y { get; set; }
}