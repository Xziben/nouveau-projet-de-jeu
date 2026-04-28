using Godot;
using System.Collections.Generic;
using TopDownShooter.Enemy;

namespace TopDownShooter.Core;

public partial class GameManager : Node
{
    [Export] public int BaseEnemiesPerWave { get; set; } = 3;
    [Export] public float MinSpawnDistanceFromPlayer { get; set; } = 250f;
    [Export] public PackedScene EnemyScene { get; set; }
    [Export] public PackedScene PlayerScene { get; set; }
    
    private readonly List<EnemyController> _activeEnemies = new();
    private Node _enemyContainer;
    private int _enemiesKilled;
    private int _currentWave = 1;
    private int _totalEnemiesToSpawn;
    private bool _waveInProgress;
    
    public static GameManager Instance { get; private set; }
    
    public int CurrentWave => _currentWave;
    public int EnemiesRemaining => _activeEnemies.Count;
    
    public override void _Ready()
    {
        GD.Print("GameManager _Ready starting...");
        
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
        
        GD.Print($"PlayerScene is null: {PlayerScene == null}");
        GD.Print($"EnemyScene is null: {EnemyScene == null}");
        
        _enemyContainer = GetNodeOrNull("Enemies") ?? new Node { Name = "Enemies" };
        if (_enemyContainer.GetParent() == null)
            AddChild(_enemyContainer);
        
        GD.Print("Calling deferred spawns...");
        // Player is now directly in Main.tscn, no need to spawn
        // CallDeferred(nameof(SpawnPlayer));
        CallDeferred(nameof(SpawnEnemies));
    }
    
    public override void _Process(double delta)
    {
        if (InputManager.Instance.IsRestartPressed)
        {
            RestartGame();
        }
    }
    
    private void SpawnPlayer()
    {
        GD.Print("SpawnPlayer called...");
        
        if (PlayerScene == null)
        {
            GD.PushError("GameManager: PlayerScene not assigned! Check Main.tscn exports.");
            return;
        }
        
        GD.Print($"PlayerScene loaded: {PlayerScene.ResourcePath}");
        
        var player = PlayerScene.Instantiate<Node2D>();
        var spawn = GetParent().GetNodeOrNull<Node2D>("PlayerSpawn");
        player.Position = spawn?.Position ?? new Vector2(400, 300);
        
        GD.Print($"Spawning player at position: {player.Position}");
        
        GetParent().AddChild(player);
        GD.Print("Player spawned successfully!");
    }
    
    private void SpawnEnemies()
    {
        if (EnemyScene == null)
        {
            GD.PushWarning("GameManager: EnemyScene not assigned");
            return;
        }
        
        _waveInProgress = true;
        _totalEnemiesToSpawn = BaseEnemiesPerWave + (_currentWave - 1) * 2;
        
        GD.Print($"WAVE {_currentWave} START! Spawning {_totalEnemiesToSpawn} enemies...");
        
        var spawnPoints = GetTree().GetNodesInGroup("EnemySpawn");
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        Vector2 playerPos = player?.Position ?? new Vector2(400, 300);
        
        for (int i = 0; i < _totalEnemiesToSpawn; i++)
        {
            var enemy = EnemyScene.Instantiate<EnemyController>();
            
            if (spawnPoints.Count > 0 && i < spawnPoints.Count)
            {
                enemy.Position = (spawnPoints[i] as Node2D).Position;
            }
            else
            {
                enemy.Position = GetValidSpawnPosition(playerPos, MinSpawnDistanceFromPlayer);
            }
            
            enemy.OnDeath += () => OnEnemyKilled(enemy);
            _activeEnemies.Add(enemy);
            _enemyContainer.AddChild(enemy);
        }
    }
    
    private Vector2 GetValidSpawnPosition(Vector2 playerPos, float minDistance)
    {
        Vector2 spawnPos;
        int attempts = 0;
        const int maxAttempts = 100;
        
        do
        {
            spawnPos = new Vector2(
                GD.RandRange(80, 720),
                GD.RandRange(80, 520)
            );
            attempts++;
        } while (spawnPos.DistanceTo(playerPos) < minDistance && attempts < maxAttempts);
        
        return spawnPos;
    }
    
    private void OnEnemyKilled(EnemyController enemy)
    {
        _activeEnemies.Remove(enemy);
        _enemiesKilled++;
        
        if (_activeEnemies.Count == 0)
        {
            OnVictory();
        }
    }
    
    private void OnVictory()
    {
        GD.Print($"WAVE {_currentWave} COMPLETE! All enemies eliminated.");
        _waveInProgress = false;
        
        GetTree().CreateTimer(2.0).Timeout += () =>
        {
            _currentWave++;
            CallDeferred(nameof(SpawnEnemies));
        };
    }
    
    public void OnPlayerDeath()
    {
        GD.Print("GAME OVER - Player died.");
        
        // Show Game Over UI
        var gameOverUI = GetTree().Root.GetNodeOrNull<UI.GameOverUI>("MainRogue/UI/GameOverUI");
        if (gameOverUI == null)
        {
            gameOverUI = GetTree().CurrentScene?.GetNodeOrNull<UI.GameOverUI>("UI/GameOverUI");
        }
        
        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
        else
        {
            GD.PushWarning("GameOverUI not found in scene!");
        }
    }
    
    public void RestartGame()
    {
        GetTree().ReloadCurrentScene();
    }
}
