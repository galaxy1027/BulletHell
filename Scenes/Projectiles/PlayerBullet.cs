using Godot;
using System;

public partial class PlayerBullet : Area2D
{
    [Export] private float speed;
    private Vector2 direction = Vector2.Up;
    private VisibleOnScreenNotifier2D notifier;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        AreaEntered += OnProjectileAreaEntered;
        notifier = GetNodeOrNull<VisibleOnScreenNotifier2D>("%PlayerBulletOnScreenNotifier");
        if (notifier != null)
        {
            notifier.ScreenExited += OnScreenExited;
        }
        else
        {
            GD.PushWarning("OrbProjectile: VisibleOnScreenNotifier2D child not found.");

        }
    }

    public override void _PhysicsProcess(double delta)
    {
        this.Position += direction.Normalized() * speed * (float)delta;
    }

    private void OnProjectileAreaEntered(Node body)
    {
        if (body is EnemyGeneric enemy)
        {
            enemy.Kill();
            QueueFree();
        }
    }
    private void OnScreenExited()
    {
        GD.Print("Freeing player projectile");
        QueueFree();
    }
}
