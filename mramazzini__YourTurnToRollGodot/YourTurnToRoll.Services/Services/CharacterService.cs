using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Interfaces.Character;
using YourTurnToRoll.Core.Interfaces.Services;

namespace YourTurnToRoll.Services.Services;

public class CharacterService(IDiceService diceService) : BaseService, ICharacterService
{
    public int RollAbilityScore(ICharacter character, Ability ability)
    {
        var roll = diceService.Roll(20);
        return roll + character.GetAbilityScore(ability);
    }

    public int RollSkillScore(ICharacter character, Skill skill)
    {
        var roll = diceService.Roll(20);
        return roll + character.GetSkillScore(skill);
    }
}