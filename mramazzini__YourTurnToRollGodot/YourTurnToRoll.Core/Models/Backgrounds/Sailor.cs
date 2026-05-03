using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Backgrounds;

public class Sailor : BaseBackground
{
    public override BackgroundType Type => BackgroundType.Sailor;
    public override string Description => "Outlanders are a background in DND";
    public override List<Skill> SkillProficiencies { get; } = new();
    public override List<IItem> StartingItems { get; } = new();
    public override string Name => "Sailor";
}