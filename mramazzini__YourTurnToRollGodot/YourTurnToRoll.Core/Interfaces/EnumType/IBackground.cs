using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.EnumType;

[EnumType(typeof(BackgroundType))]
public interface IBackground
{
    string Name { get; }
    string Description { get; }
    BackgroundType Type { get; }
    List<Skill> SkillProficiencies { get; }
    List<IItem> StartingItems { get; }
}