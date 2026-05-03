using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;
using YourTurnToRoll.Core.Models.Scene;

namespace YourTurnToRoll.CLI.Menus;

public class CampaignSelectorScene : BaseScene
{
    private readonly ICampaignManager _campaignManager;

    public CampaignSelectorScene(ICampaignManager campaignManager)
    {
        _campaignManager = campaignManager;
        OptionsMap = new Dictionary<string, Func<MenuType>>();
        foreach (CampaignType campaignType in Enum.GetValues(typeof(CampaignType)))
            OptionsMap.Add(campaignType.ToString(), () => SelectCampaign(campaignType));
    }

    public override MenuType Type { get; } = MenuType.CampaignSelector;
    public sealed override Dictionary<string, Func<MenuType>> OptionsMap { get; set; }

    private MenuType SelectCampaign(CampaignType campaignType)
    {
        _campaignManager.SelectCampaign(campaignType);
        return MenuType.MainMenu;
    }
}