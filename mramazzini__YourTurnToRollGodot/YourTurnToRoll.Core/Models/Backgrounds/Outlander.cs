using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Backgrounds;

public class Outlander : BaseBackground
{
    public override BackgroundType Type => BackgroundType.Outlander;
    public override string Name => "Outlander";
    public override string Description => "Outlanders are a background in DND";
    public override List<Skill> SkillProficiencies { get; } = new();
    public override List<IItem> StartingItems { get; } = new();
}