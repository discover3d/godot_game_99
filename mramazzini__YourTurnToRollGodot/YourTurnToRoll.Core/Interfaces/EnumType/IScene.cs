using System;
using System.Collections.Generic;
using YourTurnToRoll.Core.Attributes;
using YourTurnToRoll.Core.Enums.EnumType;

namespace YourTurnToRoll.Core.Interfaces.EnumType;
/// <summary>
/// Represents a generic scene that can be displayed.
/// </summary>
[EnumType(typeof(SceneType))]
public interface IScene
{
    /// <summary>
    /// The name of the Class. This will allow the SceneController to load this scene as a godot node.
    /// The scene name, cs file, folder name, and class name, must all match.
    /// The folder must be in Registries/Scenes/Folder_here
    /// </summary>
    string SceneName { get; }
    SceneType Type { get; }

}