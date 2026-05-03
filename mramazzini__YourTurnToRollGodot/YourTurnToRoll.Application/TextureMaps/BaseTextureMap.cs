using System;
using System.Collections.Generic;
using Godot;
using YourTurnToRollGodot.Interfaces;

namespace YourTurnToRollGodot.TextureMaps;

public abstract class BaseTextureMap<TEnum> : ITextureMap<TEnum> where TEnum : Enum
{
    public abstract Dictionary<TEnum, List<Vector2I>> _map { get; set; }
    public abstract int AtlasID { get; set; }

    public List<Vector2I> GetTextures(TEnum type)
    {
        if (_map.ContainsKey(type)) return _map[type];
        return new List<Vector2I>();
    }
}