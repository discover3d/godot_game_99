using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Managers;

public interface IDiceSetManager : IManager
{
    public IDiceSet DiceSet { get; }
    public void SelectDiceSet(DiceSetType diceSet);
}