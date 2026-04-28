using Godot;

namespace TopDownShooter.Weapons;

public partial class WeaponData : RefCounted
{
    public WeaponType Type { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Level { get; set; } = 1;
    public int MaxLevel { get; set; } = 5;
    
    // Base stats
    public float Damage { get; set; } = 1f;
    public float FireRate { get; set; } = 0.3f;
    public float ProjectileSpeed { get; set; } = 600f;
    public int ProjectileCount { get; set; } = 1;
    public float SpreadAngle { get; set; } = 0f;
    public bool IsPiercing { get; set; } = false;
    public float ExplosionRadius { get; set; } = 0f;
    public float OrbitRadius { get; set; } = 0f;
    public float OrbitSpeed { get; set; } = 0f;
    public int BurstCount { get; set; } = 1;
    public float BurstDelay { get; set; } = 0.05f;
    public float ProjectileSize { get; set; } = 1f;
    public float Lifetime { get; set; } = 2f;
    public bool IsMelee { get; set; } = false;
    public float MeleeRange { get; set; } = 0f;
    
    public WeaponData Clone()
    {
        return new WeaponData
        {
            Type = Type,
            Name = Name,
            Description = Description,
            Level = Level,
            MaxLevel = MaxLevel,
            Damage = Damage,
            FireRate = FireRate,
            ProjectileSpeed = ProjectileSpeed,
            ProjectileCount = ProjectileCount,
            SpreadAngle = SpreadAngle,
            IsPiercing = IsPiercing,
            ExplosionRadius = ExplosionRadius,
            OrbitRadius = OrbitRadius,
            OrbitSpeed = OrbitSpeed,
            BurstCount = BurstCount,
            BurstDelay = BurstDelay,
            ProjectileSize = ProjectileSize,
            Lifetime = Lifetime,
            IsMelee = IsMelee,
            MeleeRange = MeleeRange
        };
    }
    
    public void LevelUp()
    {
        if (Level < MaxLevel)
        {
            Level++;
            // Increase stats based on weapon type
            Damage *= 1.2f;
            if (Type == WeaponType.RapidFire)
                FireRate *= 0.85f;
            if (Type == WeaponType.Shotgun)
                ProjectileCount++;
            if (Type == WeaponType.OrbitingOrbs)
                ProjectileCount++;
            if (Type == WeaponType.HeavyProjectile)
                ProjectileSize *= 1.3f;
        }
    }
}
