using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Instance;

public class TileInstance : ITileInstance
{
    public void Initialize()
    {
    }

    public ITile? Data { get; private set; }

    public void InitializeRegistry(ITile instanceData)
    {
        Data = instanceData;
    }

    public int X { get; set; } = 0;
    public int Y { get; set; } = 0;
}