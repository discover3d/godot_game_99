namespace YourTurnToRollGodot.Interfaces;

public interface IHitpointHandler
{
    void TakeHit(int amount);
    void Heal(int amount);
    void ApplyTempHitpoints(int amount);
}