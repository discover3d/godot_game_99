using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Items;

public interface ILongswordItem : IItem;

public class LongswordItem : BaseItem, ILongswordItem
{
    public override string Name => "Longsword";
    public override string Description => "Longsword";
    public override WeaponType? Weapon { get; set; } = WeaponType.Longsword;
    public override ItemType Type => ItemType.Longsword;
}