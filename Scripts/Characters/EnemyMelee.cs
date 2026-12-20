using Godot;
using System;

public partial class EnemyMelee : EnemyGeneric
{

    private double elapsedSeconds = 0;
    [Export] private float angle = Mathf.Pi / 2f;
    [Export] private float anglularVelocity = 0f;
    [Export] private float speed = 2f;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        BodyEntered += OnHitboxEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        elapsedSeconds += delta;
        if (elapsedSeconds >= 2.0f && elapsedSeconds < 2.5f)
            anglularVelocity = -Mathf.Pi;
        else
            anglularVelocity = 0.0f;
        angle += anglularVelocity * (float)delta;
        Position += Vector2.FromAngle(angle) * speed;
    }
}
