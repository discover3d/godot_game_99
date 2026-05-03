using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Models.Items;

public abstract class BaseItem : IItem
{
    public virtual WeaponType? Weapon { get; set; } = null;
    public abstract ItemType Type { get; }
    public abstract string Name { get; }
    public abstract string Description { get; }

    public override string ToString()
    {
        return Name;
    }
}