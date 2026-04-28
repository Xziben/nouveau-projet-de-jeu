using Godot;
using TopDownShooter.Enemy;

namespace TopDownShooter.Core;

public partial class SpawnManager : Node
{
    [Export] public PackedScene EnemyScene { get; set; }
    [Export] public float SpawnInterval { get; set; } = 2f;
    [Export] public float MinSpawnDistance { get; set; } = 500f;
    [Export] public float MaxSpawnDistance { get; set; } = 800f;
    [Export] public int MaxEnemies { get; set; } = 50;
    
    private float _spawnTimer;
    private Node _enemyContainer;
    private Camera2D _playerCamera;
    
    public override void _Ready()
    {
        _enemyContainer = GetNodeOrNull("../Enemies") ?? new Node { Name = "Enemies" };
        if (_enemyContainer.GetParent() == null)
            GetParent().AddChild(_enemyContainer);
        
        // Find player camera
        var player = GetTree().GetFirstNodeInGroup("Player");
        if (player != null)
        {
            _playerCamera = player.GetNodeOrNull<Camera2D>("Camera2D");
        }
    }
    
    public override void _Process(double delta)
    {
        if (EnemyScene == null) return;
        
        // Count current enemies
        int enemyCount = 0;
        foreach (var child in _enemyContainer.GetChildren())
        {
            if (child.IsInGroup("Enemies"))
                enemyCount++;
        }
        
        if (enemyCount >= MaxEnemies) return;
        
        _spawnTimer -= (float)delta;
        if (_spawnTimer <= 0)
        {
            SpawnEnemy();
            _spawnTimer = SpawnInterval;
        }
    }
    
    private void SpawnEnemy()
    {
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player == null) return;
        
        Vector2 playerPos = player.GlobalPosition;
        Vector2 spawnPos = GetSpawnPositionOutsideViewport(playerPos);
        
        var enemy = EnemyScene.Instantiate<EnemyController>();
        enemy.Position = spawnPos;
        enemy.OnDeath += () => OnEnemyDeath(enemy);
        _enemyContainer.AddChild(enemy);
    }
    
    private Vector2 GetSpawnPositionOutsideViewport(Vector2 playerPos)
    {
        float angle = GD.Randf() * Mathf.Tau;
        float distance = (float)GD.RandRange(MinSpawnDistance, MaxSpawnDistance);
        
        return playerPos + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
    }
    
    private void OnEnemyDeath(EnemyController enemy)
    {
        // Drop XP orb
        var xpOrb = GD.Load<PackedScene>("res://Scenes/XPOrb.tscn")?.Instantiate<Area2D>();
        if (xpOrb != null)
        {
            xpOrb.Position = enemy.Position;
            GetParent().AddChild(xpOrb);
        }
    }
}
