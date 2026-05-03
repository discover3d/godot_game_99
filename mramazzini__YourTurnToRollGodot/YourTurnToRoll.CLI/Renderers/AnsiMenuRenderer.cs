using Spectre.Console;
using YourTurnToRoll.CLI.Interfaces;
using YourTurnToRoll.CLI.Menus;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.CLI.Rendering;

/// <summary>
///     CLI-specific renderer that uses Spectre.Console.
/// </summary>
public class AnsiMenuRenderer : IMenuRenderer
{
    public MenuType Render(IScene scene)
    {
        scene.OnDisplay();

        if (scene.OptionsMap == null || scene.OptionsMap.Count == 0)
            throw new NullReferenceException($"No options map specified for scene: {scene.Type}");

        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Choose an option")
                .AddChoices(scene.OptionsMap.Keys.ToArray())
        );

        try
        {
            return scene.Select(choice);
        }
        catch (ArgumentException)
        {
            AnsiConsole.Markup("[red]Invalid selection.[/] Press any key to continue...");
            Console.ReadKey();
            return Render(scene);
        }
    }
}