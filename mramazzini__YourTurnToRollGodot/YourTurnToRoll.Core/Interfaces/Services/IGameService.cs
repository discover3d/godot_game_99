using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Services;

/// <summary>
///     Primary Logic Controller for the game state.
/// </summary>
public interface IGameService
{
    /// <summary>
    ///     Opens the main menu and raises the <c>GameStartedEvent</c>
    /// </summary>
    Task StartGame();

    /// <summary>
    ///     Starts a new campaign based on the currently stored campaign in <c>CampaignManager</c>. Opens the CharacterSelect
    ///     Menu.
    /// </summary>
    Task BeginCampaign();

    /// <summary>
    ///     Generates the starter character, storing it in CreatureManager, and goes to the EncounterSelect scene.
    /// </summary>
    Task ResolveCharacterSelect(ICharacterPreviewInstance preview);

    /// <summary>
    ///     Generates the Encounter, storing it in EncounterManager, and goes to the Encounter scene.
    /// </summary>
    Task ResolveEncounterSelect(IEncounterPreviewInstance preview);
}