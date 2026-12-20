using Godot;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Net.NetworkInformation;


public partial class TimelineLevel1 : Node2D
{
    [Export] private PackedScene EnemyMelee;
    [Export] private PackedScene EnemyGunner;
    private Node2D EnemySpawnPoint;
    // Called when the node enters the scene tree for the first time.
    public override async void _Ready()
    {
        EnemySpawnPoint = GetNodeOrNull<Node2D>("%EnemySpawnPoint");
        await RunLevelTimeline();
    }

    public async Task RunLevelTimeline()
    {
        await SpawnLine(EnemySpawnPoint.GlobalPosition, 2, 8, 0.2f, 100);
    }

    /*
        SpawnLine

        Creates a wave of enemies, written as a task. This is to allow use of await, to manage timing of individual enemy spawning
    */
    private async Task SpawnLine(Vector2 startPos, int numberOfLines, int enemiesPerLine, float spawnTimerSeconds, float lineSpacing)
    {
        Vector2 spawnPos = startPos;
        for (int i = 0; i < enemiesPerLine; i++)
        {
            for (int j = 0; j < numberOfLines; j++)
            {
                EnemyMelee newEnemy = EnemyMelee.Instantiate<EnemyMelee>();
                newEnemy.GlobalPosition = new Vector2(spawnPos.X + (j * lineSpacing), spawnPos.Y);
                CallDeferred(Node.MethodName.AddChild, newEnemy);
            }
            spawnPos = startPos;
            await WaitSeconds(spawnTimerSeconds);
        }

    }
    private SignalAwaiter WaitSeconds(float seconds)
    {
        // ProcessAlways = false ensures timers automatically pause when SceneTree.Paused = true
        return ToSignal(GetTree().CreateTimer(seconds, processAlways: false), SceneTreeTimer.SignalName.Timeout);
    }
}
