using System.Collections.Generic;

namespace TopDownShooter.Buffs;

public static class BuffDatabase
{
    private static readonly Dictionary<BuffType, BuffData> _buffs = new()
    {
        [BuffType.DamageUp] = new()
        {
            Type = BuffType.DamageUp,
            Name = "Damage Up",
            Description = "+20% damage",
            ValueMultiplier = 1.2f,
            MaxLevel = 5
        },
        
        [BuffType.FireRateUp] = new()
        {
            Type = BuffType.FireRateUp,
            Name = "Fire Rate Up",
            Description = "+15% fire rate",
            ValueMultiplier = 1.15f,
            MaxLevel = 5
        },
        
        [BuffType.MoveSpeedUp] = new()
        {
            Type = BuffType.MoveSpeedUp,
            Name = "Speed Up",
            Description = "+10% movement speed",
            ValueMultiplier = 1.1f,
            MaxLevel = 5
        },
        
        [BuffType.ProjectileSizeUp] = new()
        {
            Type = BuffType.ProjectileSizeUp,
            Name = "Projectile Size Up",
            Description = "+25% projectile size",
            ValueMultiplier = 1.25f,
            MaxLevel = 5
        },
        
        [BuffType.AttackRangeUp] = new()
        {
            Type = BuffType.AttackRangeUp,
            Name = "Attack Range Up",
            Description = "+15% attack range",
            ValueMultiplier = 1.15f,
            MaxLevel = 5
        },
        
        [BuffType.ProjectileSpeedUp] = new()
        {
            Type = BuffType.ProjectileSpeedUp,
            Name = "Projectile Speed Up",
            Description = "+20% projectile speed",
            ValueMultiplier = 1.2f,
            MaxLevel = 5
        },
        
        [BuffType.XPMagnetUp] = new()
        {
            Type = BuffType.XPMagnetUp,
            Name = "XP Magnet",
            Description = "+30% XP pickup range",
            ValueMultiplier = 1.3f,
            MaxLevel = 5
        },
        
        [BuffType.ProjectileCountUp] = new()
        {
            Type = BuffType.ProjectileCountUp,
            Name = "Multishot",
            Description = "+1 projectile",
            ValueMultiplier = 1f, // Special handling
            MaxLevel = 3
        },
        
        [BuffType.DamageReductionUp] = new()
        {
            Type = BuffType.DamageReductionUp,
            Name = "Armor",
            Description = "-10% damage taken",
            ValueMultiplier = 0.9f, // Reduces damage
            MaxLevel = 5
        },
        
        [BuffType.CriticalChanceUp] = new()
        {
            Type = BuffType.CriticalChanceUp,
            Name = "Critical Chance",
            Description = "+10% crit chance",
            ValueMultiplier = 1f, // Special handling
            MaxLevel = 5
        }
    };
    
    public static BuffData GetBuff(BuffType type)
    {
        if (_buffs.TryGetValue(type, out var buff))
        {
            return new BuffData
            {
                Type = buff.Type,
                Name = buff.Name,
                Description = buff.Description,
                Level = buff.Level,
                MaxLevel = buff.MaxLevel,
                ValueMultiplier = buff.ValueMultiplier
            };
        }
        return null;
    }
    
    public static List<BuffData> GetAllBuffs()
    {
        var list = new List<BuffData>();
        foreach (var buff in _buffs.Values)
        {
            list.Add(GetBuff(buff.Type));
        }
        return list;
    }
}
