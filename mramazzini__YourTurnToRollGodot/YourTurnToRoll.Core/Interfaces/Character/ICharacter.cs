using YourTurnToRoll.Core.Interfaces.Creatures;
using YourTurnToRoll.Core.Interfaces.EnumType;

namespace YourTurnToRoll.Core.Interfaces.Character;

public interface ICharacter : ICreature
{
    public ISpecies Species { get; set; }
    public IBackground Background { get; set; }
    public List<IClass> Class { get; }
}