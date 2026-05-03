using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;

namespace YourTurnToRoll.CLI.Menus;

public class DiceSetMenu : BaseMenu
{
    private readonly IDiceSetManager _diceSetManager;

    public DiceSetMenu(IDiceSetManager diceSetManager)
    {
        _diceSetManager = diceSetManager;
        OptionsMap = new Dictionary<string, Func<MenuType>>();
        foreach (DiceSetType diceSetType in Enum.GetValues(typeof(DiceSetType)))
            OptionsMap.Add(diceSetType.ToString(), () => SelectDiceSet(diceSetType));
    }

    public override MenuType Type { get; } = MenuType.DiceSetMenu;

    public sealed override Dictionary<string, Func<MenuType>> OptionsMap { get; set; }

    private MenuType SelectDiceSet(DiceSetType diceSet)
    {
        _diceSetManager.SelectDiceSet(diceSet);
        return MenuType.MainMenu;
    }
}