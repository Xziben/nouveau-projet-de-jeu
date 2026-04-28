using Godot;
using System.Collections.Generic;
using System.Linq;

namespace TopDownShooter.Buffs;

public partial class BuffManager : Node
{
    public const int MaxBuffSlots = 4;
    
    private List<BuffData> _activeBuffs = new();
    
    public IReadOnlyList<BuffData> ActiveBuffs => _activeBuffs;
    
    public override void _Ready()
    {
        Name = "BuffManager";
    }
    
    public bool TryAddBuff(BuffType type)
    {
        // Check if already have this buff
        var existing = _activeBuffs.FirstOrDefault(b => b.Type == type);
        if (existing != null)
        {
            // Level up existing
            if (existing.Level < existing.MaxLevel)
            {
                existing.LevelUp();
                GD.Print($"Buff {existing.Name} leveled up to {existing.Level}!");
                ApplyBuffEffect(existing);
                return true;
            }
            return false;
        }
        
        // Add new if slots available
        if (_activeBuffs.Count < MaxBuffSlots)
        {
            var newBuff = BuffDatabase.GetBuff(type);
            if (newBuff != null)
            {
                _activeBuffs.Add(newBuff);
                GD.Print($"New buff acquired: {newBuff.Name}");
                ApplyBuffEffect(newBuff);
                return true;
            }
        }
        
        return false; // Slots full and buff not owned
    }
    
    private void ApplyBuffEffect(BuffData buff)
    {
        // Effects are applied dynamically through getters
        // This method can be used for immediate effects like healing
        
        var player = GetParent() as Player.PlayerController;
        if (player == null) return;
        
        // Apply movement speed immediately
        if (buff.Type == BuffType.MoveSpeedUp)
        {
            player.Speed = 400f * GetMoveSpeedMultiplier();
        }
        
        // Apply max health
        if (buff.Type == BuffType.DamageReductionUp)
        {
            var health = player.GetNodeOrNull<Combat.Health>("Health");
            if (health != null)
            {
                // Armor can give bonus HP
                health.MaxHealth = 2 + Mathf.FloorToInt(buff.Level * 0.5f);
            }
        }
    }
    
    // Multiplier getters for various stats
    public float GetDamageMultiplier()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.DamageUp);
        return buff?.GetTotalMultiplier() ?? 1f;
    }
    
    public float GetFireRateMultiplier()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.FireRateUp);
        return buff?.GetTotalMultiplier() ?? 1f;
    }
    
    public float GetMoveSpeedMultiplier()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.MoveSpeedUp);
        return buff?.GetTotalMultiplier() ?? 1f;
    }
    
    public float GetProjectileSizeMultiplier()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.ProjectileSizeUp);
        return buff?.GetTotalMultiplier() ?? 1f;
    }
    
    public float GetAttackRangeMultiplier()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.AttackRangeUp);
        return buff?.GetTotalMultiplier() ?? 1f;
    }
    
    public float GetProjectileSpeedMultiplier()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.ProjectileSpeedUp);
        return buff?.GetTotalMultiplier() ?? 1f;
    }
    
    public float GetXPMagnetMultiplier()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.XPMagnetUp);
        return buff?.GetTotalMultiplier() ?? 1f;
    }
    
    public int GetExtraProjectiles()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.ProjectileCountUp);
        return buff?.Level ?? 0;
    }
    
    public float GetDamageReduction()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.DamageReductionUp);
        if (buff == null) return 1f;
        // Returns damage multiplier (0.9 = 10% reduction)
        return Mathf.Pow(buff.ValueMultiplier, buff.Level);
    }
    
    public float GetCriticalChance()
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == BuffType.CriticalChanceUp);
        return (buff?.Level ?? 0) * 0.1f; // 10% per level
    }
    
    public bool HasBuff(BuffType type)
    {
        return _activeBuffs.Any(b => b.Type == type);
    }
    
    public int GetBuffLevel(BuffType type)
    {
        var buff = _activeBuffs.FirstOrDefault(b => b.Type == type);
        return buff?.Level ?? 0;
    }
    
    public int GetAvailableSlots()
    {
        return MaxBuffSlots - _activeBuffs.Count;
    }
}
