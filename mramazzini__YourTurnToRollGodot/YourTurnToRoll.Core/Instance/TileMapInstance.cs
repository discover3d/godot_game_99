using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Instance;

public class TileMapInstance : ITileMapInstance
{
    public void Initialize()
    {
    }

    public required List<ITileInstance> Tiles { get; init; }
}