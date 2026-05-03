using System;
using Godot;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRollGodot.Registries.Components;

namespace YourTurnToRollGodot.Scenes.EncounterSelector;

public partial class EncounterSelector : Control, IScene
{
    [Export] private PanelSelector[] Options { get; set; }
    public string SceneName { get; } = "EncounterSelector";

    public SceneType Type { get; } = SceneType.EncounterSelector;

    public override void _Ready()
    {
        var encounterManager = ServiceLocator.GetService<IEncounterManager>();
        var previews = encounterManager.EncounterPreviewInstances;
        if (previews.Count != Options.Length)
            throw new Exception(
                "Panels on scene does not equal encounter preview amount. Did you forget to add encounter previews?");
        for (var i = 0; i < Options.Length; i++)
        {
            var preview = previews[i];
            var panel = Options[i];
            string[] labelStrings = [];
            panel.Initialize(labelStrings, preview.GetName());
            var gameService = ServiceLocator.GetService<IGameService>();
            panel.SetOnButtonSelected(() => gameService.ResolveEncounterSelect(preview));
        }
    }
}