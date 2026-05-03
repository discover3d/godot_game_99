using System.Text;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRoll.CLI.Menus;

public class EncounterMenu(ICombatService combatService) : BaseMenu
{
    public override MenuType Type { get; } = MenuType.EncounterMenu;
    public override Dictionary<string, Func<MenuType>> OptionsMap { get; set; }

    public override void OnDisplay()
    {
        combatService.BeginCombat();
        var creaturesInCombat = combatService.GetCreatures();
        Console.Clear();
        Console.OutputEncoding = Encoding.UTF8; // Ensure UTF-8 encoding
        Console.WriteLine("Hello, World! 😊");
        Console.WriteLine("Creatures in combat:");
        foreach (var creature in creaturesInCombat) Console.WriteLine(creature.ToString());
    }
}