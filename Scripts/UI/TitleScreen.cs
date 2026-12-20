using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class TitleScreen : Control
{
    private readonly PackedScene optionsScene = GD.Load<PackedScene>("Scenes/UI/Options.tscn");
    private VBoxContainer buttonsContainer;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        buttonsContainer = GetNodeOrNull<VBoxContainer>("%ButtonsContainer");
        Button StartButton = GetNodeOrNull<Button>("%StartButton");
        Button OptionsButton = GetNodeOrNull<Button>("%OptionsButton");
        Button ExitButton = GetNodeOrNull<Button>("%ExitButton");
        StartButton.Pressed += OnStartPressed;
        OptionsButton.Pressed += OnOptionsPressed;
        ExitButton.Pressed += OnExitPressed;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    private void OnStartPressed()
    {
        GetTree().ChangeSceneToFile("Scenes/Levels/Level1.tscn");
    }
    private void OnOptionsPressed()
    {
        buttonsContainer.Visible = false;
        OptionsScreen activeOptionsScene = optionsScene.Instantiate<OptionsScreen>();
        activeOptionsScene.Closed += OnOptionsClosed;
        AddChild(activeOptionsScene);
    }

    private void OnExitPressed()
    {
        GetTree().Quit();
    }

    private void OnOptionsClosed()
    {
        buttonsContainer.Visible = true;
    }
}
