using System;
using System.Collections.Generic;
using Godot;

namespace YourTurnToRollGodot.Registries.Components;

[GlobalClass]
public partial class PanelSelector : PanelContainer
{
    private readonly List<Label> _infoLabels = new();

    [Export] public Label Title { get; set; }

    [Export] private Container InfoContainer { get; set; }
    [Export] public Button SelectButton { get; set; }
    [Export] public string[] InfoLabels { get; set; } = [];

    public override void _Ready()
    {
        Initialize(InfoLabels, "Info");
    }

    public void Initialize(string[] labels, string title)
    {
        Title.Text = title;
        foreach (var label in InfoContainer.GetChildren()) label.QueueFree();
        foreach (var l in labels)
        {
            var label = new Label();
            label.Text = l;
            _infoLabels.Add(label);
            InfoContainer.AddChild(label);
        }
    }


    public void SetOnButtonSelected(Action action)
    {
        SelectButton.Pressed += action;
    }
}