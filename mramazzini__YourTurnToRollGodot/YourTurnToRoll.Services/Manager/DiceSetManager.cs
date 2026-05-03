using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Registry;

namespace YourTurnToRoll.Services.Manager;

public class DiceSetManager(IRegistry<DiceSetType, IDiceSet> diceSetRegistry) : BaseManager, IDiceSetManager
{
    public IDiceSet DiceSet { get; private set; } = null!;

    public void SelectDiceSet(DiceSetType diceSetType)
    {
        var dice = diceSetRegistry.GetInstance(diceSetType);
        DiceSet = dice;
    }
}