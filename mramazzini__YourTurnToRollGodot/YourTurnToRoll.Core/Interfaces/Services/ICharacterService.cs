using YourTurnToRoll.Core.Enums;
using YourTurnToRoll.Core.Interfaces.Character;

namespace YourTurnToRoll.Core.Interfaces.Services;

public interface ICharacterService : IService
{
    int RollAbilityScore(ICharacter character, Ability ability);
    int RollSkillScore(ICharacter character, Skill skill);
}