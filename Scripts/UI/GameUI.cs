using Godot;
using TopDownShooter.Core;
using TopDownShooter.Player;

namespace TopDownShooter.UI;

public partial class GameUI : CanvasLayer
{
    private Label _levelLabel;
    private Label _xpLabel;
    private Label _enemiesLabel;
    private Label _healthLabel;
    
    public override void _Ready()
    {
        _levelLabel = GetNodeOrNull<Label>("LevelLabel");
        _xpLabel = GetNodeOrNull<Label>("XPLabel");
        _enemiesLabel = GetNodeOrNull<Label>("EnemiesLabel");
        _healthLabel = GetNodeOrNull<Label>("HealthLabel");
    }
    
    public override void _Process(double delta)
    {
        var player = GetTree().GetFirstNodeInGroup("Player");
        if (player != null)
        {
            var playerXP = player.GetNodeOrNull<PlayerXP>("PlayerXP");
            if (playerXP != null)
            {
                if (_levelLabel != null)
                    _levelLabel.Text = $"LEVEL: {playerXP.Level}";
                
                if (_xpLabel != null)
                    _xpLabel.Text = $"XP: {playerXP.CurrentXP} / {playerXP.XPToNextLevel}";
            }
            
            var health = player.GetNodeOrNull<TopDownShooter.Combat.Health>("Health");
            if (health != null && _healthLabel != null)
            {
                _healthLabel.Text = $"HP: {health.CurrentHealth}/{health.MaxHealth}";
            }
        }
        else if (_healthLabel != null)
        {
            _healthLabel.Text = "HP: DEAD";
        }
        
        // Count enemies
        int enemyCount = 0;
        var spawnManager = GetNodeOrNull<SpawnManager>("/root/MainRogue/SpawnManager");
        if (spawnManager != null)
        {
            var enemiesNode = spawnManager.GetNodeOrNull("../Enemies");
            if (enemiesNode != null)
            {
                foreach (var child in enemiesNode.GetChildren())
                {
                    if (child.IsInGroup("Enemies"))
                        enemyCount++;
                }
            }
        }
        
        if (_enemiesLabel != null)
            _enemiesLabel.Text = $"ENEMIES: {enemyCount}";
    }
}
