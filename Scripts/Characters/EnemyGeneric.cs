using Godot;
using System;

public partial class EnemyGeneric : Area2D
{


    public void Kill()
    {
        QueueFree();
    }

    protected void OnHitboxEntered(Node body)
    {
        if (body is Player player)
        {
            player.Kill();
        }
    }
}
