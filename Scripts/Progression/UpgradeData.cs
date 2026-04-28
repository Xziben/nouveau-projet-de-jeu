using Godot;

namespace TopDownShooter.Progression;

public enum UpgradeType
{
    Damage,
    FireRate,
    MoveSpeed,
    ProjectileSize,
    MaxHealth,
    PickupRange
}

public partial class UpgradeData : Resource
{
    [Export] public string Name { get; set; }
    [Export] public string Description { get; set; }
    [Export] public UpgradeType Type { get; set; }
    [Export] public float BaseValue { get; set; }
    [Export] public float ValuePerLevel { get; set; }
    [Export] public int MaxLevel { get; set; } = 5;
    [Export] public Texture2D Icon { get; set; }
    
    public float GetValueAtLevel(int level)
    {
        return BaseValue + (ValuePerLevel * (level - 1));
    }
}
