using YourTurnToRoll.Core.Instance;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Services.Factories.Base;

namespace YourTurnToRoll.Services.Factories;

public class EncounterPreviewFactory : IEncounterPreviewFactory
{
    public IEncounterPreviewInstance CreateFromCampaign(ICampaign campaign)
    {
        var locationDict = campaign.LocationProbabilities;
        var modifierDict = campaign.LocationModifierProbabilities;
        var preview = new EncounterPreviewInstance
        {
            Location = ResolveProbability(locationDict),
            LocationModifier = ResolveProbability(modifierDict)
        };

        return preview;
    }

    private T ResolveProbability<T>(Dictionary<T, int> probabilities) where T : notnull
    {
        var sum = probabilities.Values.Sum();

        var random = new Random();
        var randomIndex = random.Next(0, sum);
        var cumulative = 0;
        foreach (var pair in probabilities)
        {
            cumulative += pair.Value;
            if (randomIndex < cumulative)
                return pair.Key;
        }

        throw new InvalidOperationException("Probability resolution failed. Check input values.");
    }
}