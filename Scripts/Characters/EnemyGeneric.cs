using Godot;
using System;

public partial class EnemyGeneric : Area2D
{
    [Export] public float OrbFireTimer;
    private float currentOrbFireTimer;
    private OrbRingSpawner orbSpawner;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        BodyEntered += OnProjectileAreaEntered;
        orbSpawner = GetNodeOrNull<OrbRingSpawner>("%EnemyOrbSpawnerGeneric");
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        currentOrbFireTimer -= (float)delta;
        if (currentOrbFireTimer < 0)
        {
            currentOrbFireTimer = OrbFireTimer;
            orbSpawner.Fire();
        }
    }

    public void Kill()
    {
        QueueFree();
    }

    private void OnProjectileAreaEntered(Node body)
    {
        if (body is Player player)
        {
            player.Kill();
        }
    }
}
