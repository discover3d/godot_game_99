using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Items;

public interface IScimitarItem : IItem;

public class ScimitarItem : BaseItem, IScimitarItem
{
    public override ItemType Type { get; } = ItemType.Scimitar;
    public override string Name { get; } = "Scimitar";
    public override string Description { get; } = "Scimitars are a item";
    public override WeaponType? Weapon { get; set; } = WeaponType.Scimitar;
}