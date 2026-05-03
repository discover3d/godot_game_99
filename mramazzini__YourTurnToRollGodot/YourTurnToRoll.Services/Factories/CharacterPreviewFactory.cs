using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Instance;
using YourTurnToRoll.Core.Interfaces.Factories;
using YourTurnToRoll.Core.Interfaces.Instances;

namespace YourTurnToRoll.Services.Factories;

public class CharacterPreviewFactory : ICharacterPreviewFactory
{
    private readonly string[] _randomNames =
    [
        "Alden",
        "Beatrix",
        "Cedric",
        "Daphne",
        "Elias",
        "Fiona",
        "Gideon",
        "Hazel",
        "Isaac",
        "Jasmine",
        "Kai",
        "Luna",
        "Milo",
        "Nova",
        "Orion",
        "Piper",
        "Quinn",
        "Rowan",
        "Sylvia",
        "Theodore",
        "Ulysses",
        "Vera",
        "Wesley",
        "Xander",
        "Yvette",
        "Zane"
    ];


    public ICharacterPreviewInstance GenerateRandomCharacterPreview()
    {
        var scores = new Dictionary<Ability, int>();
        foreach (var ability in Enum.GetValues(typeof(Ability))) scores[(Ability)ability] = 10;
        var instance = new CharacterPreviewInstance
        {
            Id = Guid.NewGuid(),
            Species = (SpeciesType)Random.Shared.Next(0, 3),
            Background = (BackgroundType)Random.Shared.Next(0, 2),
            Abilities = scores,
            Name = _randomNames[Random.Shared.Next(0, _randomNames.Length)]
        };
        return instance;
    }
}