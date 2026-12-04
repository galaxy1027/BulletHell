using Godot;
using System.Collections.Generic;

public partial class OrbRingSpawner : Node2D
{
    [Export] public PackedScene orbScene;
    [Export] public int orbCount;
    [Export] public int fireCount;
    [Export] public float fireDelay;
    [Export] public float fireOffsetDeg;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        SpawnSequence();

    }

    public async void SpawnSequence()
    {
        float currentOffsetRad = 0;
        for (int i = 0; i < fireCount; i++)
        {
            for (int j = 0; j < orbCount; j++)
            {
                int orbSpeed = 50;
                OrbProjectile orb = orbScene.Instantiate<OrbProjectile>();
                orb.GlobalPosition = this.GlobalPosition;
                float orbDirectionRadians = ((2 * Mathf.Pi / orbCount) * j) + currentOffsetRad;
                float orbDirectionX = Mathf.Cos(orbDirectionRadians);
                float orbDirectionY = Mathf.Sin(orbDirectionRadians);
                Vector2 orbDirection = new Vector2(orbDirectionX, orbDirectionY);
                orb.Initialize(orbDirection, orbSpeed);
                GetTree().CurrentScene.AddChild(orb);
            }
            GD.Print("Firing");
            await ToSignal(GetTree().CreateTimer(fireDelay), SceneTreeTimer.SignalName.Timeout);
            currentOffsetRad += fireOffsetDeg * (Mathf.Pi / 180);
        }
        //GD.Print("Freeing Spawner");
        //QueueFree();
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }
}
