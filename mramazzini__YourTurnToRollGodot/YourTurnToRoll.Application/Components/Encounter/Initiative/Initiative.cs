using Godot;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Events;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRollGodot.Components.Encounter.Initiative;

public partial class Initiative : PanelContainer
{
    [Export] private Label Content { get; set; }

    private ICombatService CombatService { get; set; }

    public override void _Ready()
    {
        CombatService = ServiceLocator.GetService<ICombatService>();
        var eventBus = ServiceLocator.GetService<IEventBus>();
        eventBus.Listen<InitiativeRolledEvent>(OnInitiativeRolled);
        eventBus.Listen<TurnBeganEvent>(OnTurnBegan);
    }

    private void OnTurnBegan(TurnBeganEvent e)
    {
        ReDraw();
    }

    private void OnInitiativeRolled(InitiativeRolledEvent e)
    {
        ReDraw();
    }

    private void ReDraw()
    {
        Content.Text = "";
        var creatureInitiatives = CombatService.Initiative;
        var turnId = CombatService.CurrentTurn;
        foreach (var creature in creatureInitiatives)
        {
            var id = creature.Key;
            var val = creature.Value;
            var creatureInstance = CombatService.GetCreature(id);
            if (creatureInstance.Id == turnId) Content.Text += "- ";
            Content.Text += $"{creatureInstance.Data.Name}: {val}\n";
        }
    }
}