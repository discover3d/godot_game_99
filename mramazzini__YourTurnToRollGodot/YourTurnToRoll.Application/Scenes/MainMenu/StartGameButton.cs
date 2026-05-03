using Godot;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRollGodot.Scenes.MainMenu;

public partial class StartGameButton : Button
{
    private IGameService _gameService;

    public override void _Ready()
    {
        _gameService = ServiceLocator.GetService<IGameService>();
    }

    public void OnPressed()
    {
        _gameService.BeginCampaign();
    }
}