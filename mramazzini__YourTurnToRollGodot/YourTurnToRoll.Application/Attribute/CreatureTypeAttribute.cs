using System;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRollGodot.Attribute;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class CreatureTypeAttribute(CreatureType type) : System.Attribute
{
    public CreatureType Type { get; } = type;
}