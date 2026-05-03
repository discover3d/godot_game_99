using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Items;

public interface ILongbowItem : IItem;

public class LongbowItem : BaseItem, ILongbowItem
{
    public override ItemType Type => ItemType.Longbow;
    public override string Name => "Longbow";
    public override string Description => "Longbows are a weapon";
    public override WeaponType? Weapon { get; set; } = WeaponType.Longbow;
}