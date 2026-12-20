using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class PauseScreen : Control
{
    private readonly PackedScene optionsScene = GD.Load<PackedScene>("Scenes/UI/Options.tscn");
    private VBoxContainer buttonsContainer;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        buttonsContainer = GetNodeOrNull<VBoxContainer>("%ButtonsContainer");
        Button ResumeButton = GetNodeOrNull<Button>("%ResumeButton");
        Button OptionsButton = GetNodeOrNull<Button>("%OptionsButton");
        Button ReturnButton = GetNodeOrNull<Button>("%ReturnButton");
        ResumeButton.Pressed += OnResumePressed;
        OptionsButton.Pressed += OnOptionsPressed;
        ReturnButton.Pressed += OnReturnPressed;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("Player_Pause"))
        {
            GD.Print("Pausing");
            bool paused = !GetTree().Paused;
            GetTree().Paused = paused;
            this.Visible = paused;
        }
    }

    private void OnResumePressed()
    {
        this.Visible = false;
        GetTree().Paused = false;
    }
    private void OnOptionsPressed()
    {
        buttonsContainer.Visible = false;
        OptionsScreen activeOptionsScene = optionsScene.Instantiate<OptionsScreen>();
        activeOptionsScene.Closed += OnOptionsClosed;
        AddChild(activeOptionsScene);
    }

    private void OnReturnPressed()
    {
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile("Scenes/UI/TitleScreen.tscn");
    }
    private void OnOptionsClosed()
    {
        buttonsContainer.Visible = true;
    }
}
