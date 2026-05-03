using YourTurnToRoll.Core.Interfaces.Events;

namespace YourTurnToRoll.Core.Models.Actions;

public class MoveAction : IAction
{
    public MoveAction(int x, int y)
    {
        TargetX = x;
        TargetY = y;
    }

    public int TargetX { get; init; }
    public int TargetY { get; init; }
}