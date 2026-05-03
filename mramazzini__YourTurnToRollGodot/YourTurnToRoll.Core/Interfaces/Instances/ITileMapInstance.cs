namespace YourTurnToRoll.Core.Interfaces.Instances;

public interface ITileMapInstance : IInstance
{
    List<ITileInstance> Tiles { get; }
}