using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.Managers;

namespace YourTurnToRoll.CLI.Menus;

public class EncounterChoice(IEncounterManager encounterManager, ICampaignManager campaignManager) : BaseMenu
{
    public override MenuType Type => MenuType.EncounterChoice;
    public sealed override Dictionary<string, Func<MenuType>> OptionsMap { get; set; } = new();

    private MenuType SelectEncounterPreview(IEncounterPreviewInstance encounterPreviewInstance)
    {
        encounterManager.InitializeEncounter(encounterPreviewInstance);
        return MenuType.EncounterMenu;
    }

    public override void OnDisplay()
    {
        var campaign = campaignManager.Campaign.Type;
        var previews = encounterManager.GenerateEncounterPreviews(campaign);
        OptionsMap = new Dictionary<string, Func<MenuType>>();
        for (var i = 0; i < previews.Count; i++)
        {
            var i1 = i;
            OptionsMap.Add(
                $"{i} - {previews[i]}" ?? throw new InvalidOperationException(),
                () => SelectEncounterPreview(previews[i1])
            );
        }
    }
}