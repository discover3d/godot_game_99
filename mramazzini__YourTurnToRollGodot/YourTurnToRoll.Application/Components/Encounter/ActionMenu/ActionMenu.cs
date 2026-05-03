using System;
using Godot;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRollGodot.Components.Encounter.ActionMenu;

public partial class ActionMenu : PanelContainer
{
    private readonly ICombatService _combatService = ServiceLocator.GetService<ICombatService>();
    private readonly IEventBus _eventBus = ServiceLocator.GetService<IEventBus>();

    [Export] public Label SpeedLabel { get; set; }

    public override void _Ready()
    {
        Visible = false;
        _eventBus.Listen<OpenUserMenuEvent>(OnMenuOpen);
    }

    private void OnMenuOpen(OpenUserMenuEvent obj)
    {
        Visible = true;
        var creature = _combatService.GetCreatureFromCurrentTurn();
        if (creature == null) Console.WriteLine("No creature found");
        SpeedLabel.Text = $"{creature.Data.GetSpeed()} ft remaining";
    }
}