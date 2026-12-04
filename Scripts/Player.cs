using Godot;
using System;

public partial class Player : CharacterBody2D
{
    [Export] public float speed = 300.0f;
    [Export] public float slowSpeed = 150.0f;
    [Export] public int lives = 3;
    private float current_speed;
    private Ui ui_ref;
    private Vector2 player_direction;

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
    }

    public override void _Process(double delta)
    {
        HandleInput();
    }

    public override void _PhysicsProcess(double delta)
    {
        this.Velocity = player_direction * current_speed;
        MoveAndSlide();
    }

    public void Kill()
    {
        lives -= 1;
        GD.Print("Player Died");
        ui_ref.UpdateLifeCounter(lives);
    }
}
