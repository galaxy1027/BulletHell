using Godot;
using System;

public partial class Player : CharacterBody2D
{
    [Export] public float speed = 300.0f;
    [Export] public float slowSpeed = 150.0f;
    [Export] private float fireDelay = 0.2f;
    [Export] public int lives = 3;
    [Export] private PackedScene bulletScene;
    private float current_speed;
    private Ui ui_ref;
    private Vector2 player_direction;
    private float fireTimer;
    private bool firing;

    public override void _Ready()
    {
        GD.Print("Player Ready");
        ui_ref = GetNode<Ui>("%UI");
        ui_ref.UpdateLifeCounter(lives);
        current_speed = speed;
    }

    private void HandleInput()
    {
        player_direction = Input.GetVector("Player_Left", "Player_Right", "Player_Up", "Player_Down");
        if (Input.IsActionJustPressed("Player_Slow"))
        {
            current_speed = slowSpeed;
        }
        else if (Input.IsActionJustReleased("Player_Slow"))
        {
            current_speed = speed;
        }
        firing = Input.IsActionPressed("Player_Fire");
    }

    public override void _Process(double delta)
    {
        HandleInput();
        if (fireTimer > 0.0f)
        {
            fireTimer -= (float)delta;
        }

        if (firing && fireTimer <= 0.0f)
        {
            Fire();
            fireTimer = fireDelay;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        this.Velocity = player_direction * current_speed;
        MoveAndSlide();
    }

    public void Fire()
    {
        GD.Print("Player Firing");
        PlayerBullet leftBullet = bulletScene.Instantiate<PlayerBullet>();
        PlayerBullet rightBullet = bulletScene.Instantiate<PlayerBullet>();
        leftBullet.GlobalPosition = this.GlobalPosition + new Vector2(-2, 0);
        rightBullet.GlobalPosition = this.GlobalPosition + new Vector2(2, 0);
        GetTree().CurrentScene.AddChild(leftBullet);
        GetTree().CurrentScene.AddChild(rightBullet);
        fireTimer = 0;
    }

    public void Kill()
    {
        lives -= 1;
        GD.Print("Player Died");
        ui_ref.UpdateLifeCounter(lives);
    }
}
