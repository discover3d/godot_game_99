using System;
using Godot;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Interfaces.Services;
using YourTurnToRollGodot.Registries.Components;

namespace YourTurnToRollGodot.Scenes.CharacterSelector;

public partial class CharacterSelector : Control, IScene
{
    [Export] private PanelSelector[] Options { get; set; }
    public string SceneName => "CharacterSelector";
    public SceneType Type { get; } = SceneType.CharacterSelector;

    public override async void _Ready()
    {
        try
        {
            var creatureManager = ServiceLocator.GetService<ICreatureManager>();
            var previews = creatureManager.Previews;
            if (Options.Length == 0) throw new Exception("No options specified");
            for (var i = 0; i < Options.Length; i++)
            {
                var option = Options[i];
                InsertCharacterPreview(option, previews[i]);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    public void InsertCharacterPreview(PanelSelector panel, ICharacterPreviewInstance preview)
    {
        string[] labelTexts =
            [$"Background: {preview.Background.ToString()}", $"Species: {preview.Species.ToString()}"];
        panel.Initialize(labelTexts, preview.Name);
        var gameService = ServiceLocator.GetService<IGameService>();
        panel.SelectButton.Pressed += async () => await gameService.ResolveCharacterSelect(preview);
    }
}