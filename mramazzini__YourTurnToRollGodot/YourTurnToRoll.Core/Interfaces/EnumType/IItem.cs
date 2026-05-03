using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.EnumType;

[EnumType(typeof(ItemType))]
public interface IItem
{
    string Name { get; }
    string Description { get; }
    WeaponType? Weapon { get; set; }
    ItemType Type { get; }
}