using YourTurnToRoll.Core.Enums;

namespace YourTurnToRoll.Core.Models.Util;

public record Damage
{
    public required DamageType DamageType { get; init; }
    public int DiceCount { get; init; }
    public DiceSideCount Dice { get; init; }

    public void Deconstruct(out int diceCount, out DiceSideCount dice, out DamageType type)
    {
        diceCount = DiceCount;
        dice = Dice;
        type = DamageType;
    }
}