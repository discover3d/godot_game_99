using System;
using Godot;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;

namespace YourTurnToRollGodot.Scenes.MainMenu;

public partial class DiceSelectButton : OptionButton
{
    private IDiceSetManager _diceSetManager;

    public override void _Ready()
    {
        _diceSetManager = ServiceLocator.GetService<IDiceSetManager>();
        var items = Enum.GetValues(typeof(DiceSetType));
        RemoveItem(0);
        foreach (var item in items) AddItem(item.ToString(), item.GetHashCode());
    }

    public void OnSelectDiceSet(int index)
    {
        var diceSetType = (DiceSetType)index;
        _diceSetManager.SelectDiceSet(diceSetType);
    }
}