using Godot;
using System;
using TopDownShooter.Progression;

namespace TopDownShooter.Player;

public partial class PlayerXP : Node
{
    [Export] public int CurrentXP { get; private set; }
    [Export] public int Level { get; private set; } = 1;
    [Export] public int BaseXPToNextLevel { get; set; } = 50;
    [Export] public float XPMultiplier { get; set; } = 1.3f;
    
    public int XPToNextLevel => Mathf.FloorToInt(BaseXPToNextLevel * Mathf.Pow(XPMultiplier, Level - 1));
    public int XPRemaining => XPToNextLevel - CurrentXP;
    public float Progress => (float)CurrentXP / XPToNextLevel;
    
    public event Action<int> OnLevelUp;
    public event Action<int> OnXPGained;
    
    public override void _Ready()
    {
        Name = "PlayerXP";
    }
    
    public void GainXP(int amount)
    {
        if (amount <= 0) return;
        
        CurrentXP += amount;
        OnXPGained?.Invoke(amount);
        
        while (CurrentXP >= XPToNextLevel)
        {
            LevelUp();
        }
    }
    
    private void LevelUp()
    {
        CurrentXP -= XPToNextLevel;
        Level++;
        OnLevelUp?.Invoke(Level);
        
        GD.Print($"LEVEL UP! Level {Level} reached!");
        
        // Trigger upgrade selection
        var upgradeSystem = GetTree().Root.GetNodeOrNull<UpgradeSystem>("MainRogue/UpgradeSystem");
        if (upgradeSystem == null)
        {
            // Try alternative paths
            upgradeSystem = GetTree().CurrentScene?.GetNodeOrNull<UpgradeSystem>("UpgradeSystem");
        }
        upgradeSystem?.ShowUpgradeSelection();
    }
}
