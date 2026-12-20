using Godot;
using System;

public partial class EnemyGunner : EnemyGeneric
{
    [Export] public float OrbFireTimer;
    private float currentOrbFireTimer;
    private OrbRingSpawner orbSpawner;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        BodyEntered += OnHitboxEntered;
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


}
