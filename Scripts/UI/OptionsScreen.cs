using Godot;
using System;

public partial class OptionsScreen : Control
{
    Button FullscreenButton, VSyncButton, BackButton;

    [Signal] public delegate void ClosedEventHandler();
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        FullscreenButton = GetNodeOrNull<Button>("%FullscreenButton");
        VSyncButton = GetNodeOrNull<Button>("%VSyncButton");
        BackButton = GetNodeOrNull<Button>("%BackButton");
        FullscreenButton.Pressed += OnFullscreenPressed;
        VSyncButton.Pressed += OnVSyncPressed;
        BackButton.Pressed += OnBackPressed;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    void OnFullscreenPressed()
    {
        if (DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Fullscreen)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
            FullscreenButton.Text = "Fullscreen: Off";
        }
        else
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            FullscreenButton.Text = "Fullscreen: On";
        }
    }
    void OnVSyncPressed()
    {
        if (DisplayServer.WindowGetVsyncMode() == DisplayServer.VSyncMode.Enabled)
        {
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            VSyncButton.Text = "V-Sync: Off";
        }
        else
        {
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Enabled);
            VSyncButton.Text = "V-Sync: On";

        }
    }
    void OnBackPressed()
    {
        EmitSignal(SignalName.Closed);
        QueueFree();
    }
}
