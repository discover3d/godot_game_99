using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Core.Interfaces.Factories;

public interface ICharacterPreviewFactory : IFactory<ICharacterPreviewInstance>
{
    ICharacterPreviewInstance GenerateRandomCharacterPreview();
}