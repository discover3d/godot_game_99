using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

// ReSharper disable VirtualMemberCallInConstructor

namespace YourTurnToRoll.Core.Models.Campaigns;

public abstract class BaseCampaign : ICampaign
{
    protected BaseCampaign()
    {
        LocationProbabilities = InitializeLocationProbabilities();
        LocationModifierProbabilities = InitializeLocationModifierProbabilities();
    }

    public Dictionary<LocationModifierType, int> LocationModifierProbabilities { get; set; }
    public abstract string Name { get; set; }
    public abstract string Description { get; set; }
    public abstract CampaignType Type { get; set; }

    public Dictionary<LocationType, int> LocationProbabilities { get; set; }

    protected virtual Dictionary<LocationType, int> InitializeLocationProbabilities()
    {
        Console.WriteLine($"Warning: LocationProbabilities are not initialized in campaign: {Name}");
        return Enum.GetValues(typeof(LocationType))
            .Cast<LocationType>()
            .ToDictionary(location => location, _ => 1);
    }

    protected virtual Dictionary<LocationModifierType, int> InitializeLocationModifierProbabilities()
    {
        Console.WriteLine($"Warning: LocationModifierProbabilities are not initialized in campaign: {Name}");
        return Enum.GetValues(typeof(LocationModifierType))
            .Cast<LocationModifierType>()
            .ToDictionary(locationModifier => locationModifier, _ => 1);
    }

    public override string ToString()
    {
        return Name;
    }
}