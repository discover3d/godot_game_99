using System;
using Godot;

namespace YourTurnToRollGodot.Interfaces;

public interface ISceneLoader
{
    PackedScene LocateScene<T>() where T : Node;
    T LoadScene<T>() where T : Node;

    T LoadSceneFromType<T>(Type type) where T : Node;
}