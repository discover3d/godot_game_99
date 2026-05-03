using System;
using Godot;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRollGodot.Components.Encounter.EncounterHud;

public partial class EncounterHud : CanvasLayer
{
    private readonly IEventBus _eventBus = ServiceLocator.GetService<IEventBus>();
    private ICombatService _combatService;

    public override void _Ready()
    {
        _combatService = ServiceLocator.GetService<ICombatService>();
        _eventBus.Listen<OpenUserMenuEvent>(OnMenuOpen);
        foreach (var id in _combatService.Initiative) Console.WriteLine(id);
    }

    private void OnMenuOpen(OpenUserMenuEvent obj)
    {
        Visible = true;
    }
}