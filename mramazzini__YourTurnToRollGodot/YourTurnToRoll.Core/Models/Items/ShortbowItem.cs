using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Items;

public interface IShortbowItem : IItem;

public class ShortbowItem : BaseItem, IShortbowItem
{
    public override ItemType Type => ItemType.Shortbow;
    public override string Name => "Shortbow";
    public override string Description => "Shortbows are a item";
    public override WeaponType? Weapon { get; set; } = WeaponType.Shortbow;
}