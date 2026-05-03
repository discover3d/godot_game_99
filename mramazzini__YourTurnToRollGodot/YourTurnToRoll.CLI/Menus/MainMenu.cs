using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;

namespace YourTurnToRoll.CLI.Menus;

public enum MainMenuOptions
{
    SelectDiceSet,
    SelectCampaign,
    StartGame,
    Exit
}

public class MainMenu : BaseMenu
{
    private readonly ICampaignManager _campaignManager;
    private readonly IDiceSetManager _diceSetManager;
    private readonly IGameStateService _gameStateManager;

    public MainMenu(IDiceSetManager diceSetManager, ICampaignManager campaignManager,
        IGameStateService gameStateManager)
    {
        _gameStateManager = gameStateManager;
        _diceSetManager = diceSetManager;
        _campaignManager = campaignManager;
        OptionsMap = new Dictionary<string, Func<MenuType>>
        {
            { MainMenuOptions.SelectDiceSet.ToString(), SelectDiceSet },
            { MainMenuOptions.SelectCampaign.ToString(), SelectCampaign },
            { MainMenuOptions.StartGame.ToString(), StartGame },
            { MainMenuOptions.Exit.ToString(), Exit }
        };
    }

    public override MenuType Type => MenuType.MainMenu;
    public sealed override Dictionary<string, Func<MenuType>> OptionsMap { get; set; }

    private MenuType SelectDiceSet()
    {
        return MenuType.DiceSetMenu;
    }

    private static MenuType SelectCampaign()
    {
        Console.WriteLine("Campaign selected.");
        return MenuType.CampaignSelector;
    }

    private static MenuType Exit()
    {
        Console.WriteLine("Exiting...");
        return MenuType.Quit;
    }

    private static string GenerateSeed()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        var seed = new string(Enumerable.Repeat(chars, 6)
            .Select(s => s[random.Next(s.Length)]).ToArray());
        return seed;
    }

    private MenuType StartGame()
    {
        Console.WriteLine("Starting game...");
        var seed = GenerateSeed();
        _gameStateManager.BeginCampaign(seed);
        return MenuType.EncounterChoice;
    }

    public override void OnDisplay()
    {
        Console.WriteLine($"Current Dice Set: {_diceSetManager.DiceSet}");
        Console.WriteLine($"Current Campaign: {_campaignManager.Campaign}");
    }
}