using Godot;

namespace YourTurnToRollGodot.Interfaces;

public interface IHudController
{
    public void LoadHudScene<T>() where T : Control;
}