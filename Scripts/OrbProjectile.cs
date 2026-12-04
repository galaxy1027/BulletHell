using Godot;
using System;

public partial class OrbProjectile : Area2D
{
    [Export] private Vector2 direction;
    [Export] private int speed;
    private VisibleOnScreenNotifier2D notifier;


    public void Initialize(Vector2 direction, int speed)
    {
        this.direction = direction;
        this.speed = speed;
    }
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        BodyEntered += OnProjectileAreaEntered;
        notifier = GetNodeOrNull<VisibleOnScreenNotifier2D>("%OnScreenNotifier");
        if (notifier != null)
        {
            notifier.ScreenExited += OnScreenExited;
        }
        else
        {
            GD.PushWarning("OrbProjectile: VisibleOnScreenNotifier2D child not found.");

        }
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    public override void _PhysicsProcess(double delta)
    {
        this.Position += direction.Normalized() * speed * (float)delta;
    }

    private void OnProjectileAreaEntered(Node body)
    {
        if (body is Player player)
        {
            player.Kill();
        }
        QueueFree();
    }

    private void OnScreenExited()
    {
        GD.Print("Freeing projectile");
        QueueFree();
    }
}
