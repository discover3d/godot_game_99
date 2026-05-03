using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Events;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Managers;

public interface IEncounterManager : IManager
{
    IEncounterInstance CurrentEncounterInstance { get; }
    List<IEncounterPreviewInstance> EncounterPreviewInstances { get; }

    /// <summary>
    ///     Creates an Encounter given the preview and stores it in <c>CurrentEncounterInstance</c>
    /// </summary>
    /// <param name="previewInstance">An IEncounterPreview instance which describes the basics of the encounter.</param>
    Task InitializeEncounter(IEncounterPreviewInstance previewInstance);

    /// <summary>
    ///     Creates a list of encounter previews and stores it in <c>EncounterPreviewInstances</c>
    /// </summary>
    /// <param name="campaignType">The Enum Campaign to base the generation</param>
    Task GenerateEncounterPreviews(CampaignType campaignType);

    /// <summary>
    ///     Event Trigger for when an encounter occurs.
    /// </summary>
    /// <param name="e">Event arguments</param>
    protected void OnEncounterStarted(EncounterStartedEvent e);
}