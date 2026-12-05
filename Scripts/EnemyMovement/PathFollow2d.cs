using Godot;
using System;

public partial class PathFollow2d : PathFollow2D
{
    [Export] private float speed = 0.2f;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        ProgressRatio += (float)delta * speed;
        if (ProgressRatio >= 1)
        {
            QueueFree();
        }
    }
}
