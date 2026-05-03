using System;
using Godot;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Managers;

namespace YourTurnToRollGodot.Scenes.MainMenu;

public partial class CampaignSelectButton : OptionButton
{
    private ICampaignManager _campaignManager;

    public override void _Ready()
    {
        _campaignManager = ServiceLocator.GetService<ICampaignManager>();
        var items = Enum.GetValues(typeof(CampaignType));
        RemoveItem(0);
        foreach (var item in items) AddItem(item.ToString(), item.GetHashCode());
    }

    public void OnCampaignSelected(int index)
    {
        var campaignType = (CampaignType)index;
        _campaignManager.SelectCampaign(campaignType);
    }
}