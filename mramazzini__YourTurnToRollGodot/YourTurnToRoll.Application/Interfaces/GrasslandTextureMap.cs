using System;
using System.Collections.Generic;
using Godot;

namespace YourTurnToRollGodot.Interfaces;

public interface ITextureMap<in TEnum> where TEnum : Enum
{
    public List<Vector2I> GetTextures(TEnum type);
}