using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Factories;

public interface IEncounterFactory : IFactory<IEncounterInstance>
{
    IEncounterInstance CreateFromEncounterPreview(IEncounterPreviewInstance previewInstance);
}