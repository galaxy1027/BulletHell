using Godot;
using System;

public partial class Ui : Control
{
    private RichTextLabel life_counter_ref;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        life_counter_ref = GetNodeOrNull<RichTextLabel>("%LifeCounter");

    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    public void UpdateLifeCounter(int lives)
    {
        if (life_counter_ref == null)
        {
            GetNodeOrNull<RichTextLabel>("%LifeCounter");
        }
        if (life_counter_ref != null)
        {
            life_counter_ref.Text = $"Lives: {lives}";
        }
    }
}
