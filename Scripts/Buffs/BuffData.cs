using Godot;

namespace TopDownShooter.Buffs;

public partial class BuffData : RefCounted
{
    public BuffType Type { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Level { get; set; } = 1;
    public int MaxLevel { get; set; } = 5;
    
    // Multiplier value (1.0 = base, 1.2 = +20%)
    public float ValueMultiplier { get; set; } = 1.2f;
    
    public void LevelUp()
    {
        if (Level < MaxLevel)
        {
            Level++;
            // Diminishing returns after level 3
            if (Level > 3)
                ValueMultiplier += 0.1f;
            else
                ValueMultiplier += 0.2f;
        }
    }
    
    public float GetTotalMultiplier()
    {
        return Mathf.Pow(ValueMultiplier, Level);
    }
}
