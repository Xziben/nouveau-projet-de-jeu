using System.Collections.Generic;

namespace TopDownShooter.Weapons;

public static class WeaponDatabase
{
    private static readonly Dictionary<WeaponType, WeaponData> _weapons = new()
    {
        [WeaponType.BasicShot] = new()
        {
            Type = WeaponType.BasicShot,
            Name = "Basic Shot",
            Description = "Reliable single projectile",
            Damage = 10,
            FireRate = 0.25f,
            ProjectileSpeed = 800f,
            ProjectileCount = 1,
            ProjectileSize = 1f,
            Lifetime = 2f
        },
        
        [WeaponType.DoubleShot] = new()
        {
            Type = WeaponType.DoubleShot,
            Name = "Double Shot",
            Description = "Two projectiles in V formation",
            Damage = 8,
            FireRate = 0.3f,
            ProjectileSpeed = 750f,
            ProjectileCount = 2,
            SpreadAngle = 15f,
            ProjectileSize = 1f,
            Lifetime = 2f
        },
        
        [WeaponType.Shotgun] = new()
        {
            Type = WeaponType.Shotgun,
            Name = "Shotgun",
            Description = "Multiple projectiles, short range",
            Damage = 6,
            FireRate = 0.5f,
            ProjectileSpeed = 500f,
            ProjectileCount = 5,
            SpreadAngle = 30f,
            ProjectileSize = 0.8f,
            Lifetime = 0.8f
        },
        
        [WeaponType.RapidFire] = new()
        {
            Type = WeaponType.RapidFire,
            Name = "Rapid Fire",
            Description = "Very fast, low damage",
            Damage = 4,
            FireRate = 0.08f,
            ProjectileSpeed = 900f,
            ProjectileCount = 1,
            ProjectileSize = 0.7f,
            Lifetime = 1.5f
        },
        
        [WeaponType.PiercingShot] = new()
        {
            Type = WeaponType.PiercingShot,
            Name = "Piercing Shot",
            Description = "Goes through enemies",
            Damage = 15,
            FireRate = 0.4f,
            ProjectileSpeed = 700f,
            ProjectileCount = 1,
            IsPiercing = true,
            ProjectileSize = 1.2f,
            Lifetime = 3f
        },
        
        [WeaponType.OrbitingOrbs] = new()
        {
            Type = WeaponType.OrbitingOrbs,
            Name = "Orbiting Orbs",
            Description = "Orbs that circle the player",
            Damage = 8,
            FireRate = 0.1f, // Continuous damage
            ProjectileSpeed = 0,
            ProjectileCount = 2,
            OrbitRadius = 80f,
            OrbitSpeed = 3f,
            IsMelee = true,
            MeleeRange = 80f,
            Lifetime = 999f
        },
        
        [WeaponType.ExplosionArea] = new()
        {
            Type = WeaponType.ExplosionArea,
            Name = "Explosion",
            Description = "Short range area damage",
            Damage = 20,
            FireRate = 0.6f,
            ProjectileSpeed = 0,
            ProjectileCount = 1,
            ExplosionRadius = 100f,
            IsMelee = true,
            MeleeRange = 100f,
            Lifetime = 0.1f
        },
        
        [WeaponType.BurstFire] = new()
        {
            Type = WeaponType.BurstFire,
            Name = "Burst Fire",
            Description = "3-shot burst",
            Damage = 8,
            FireRate = 0.4f,
            ProjectileSpeed = 800f,
            ProjectileCount = 1,
            BurstCount = 3,
            BurstDelay = 0.08f,
            ProjectileSize = 1f,
            Lifetime = 2f
        },
        
        [WeaponType.LaserBeam] = new()
        {
            Type = WeaponType.LaserBeam,
            Name = "Laser Beam",
            Description = "Instant hit, line damage",
            Damage = 12,
            FireRate = 0.35f,
            ProjectileSpeed = 9999f,
            ProjectileCount = 1,
            IsPiercing = true,
            ProjectileSize = 0.5f,
            Lifetime = 0.05f
        },
        
        [WeaponType.HeavyProjectile] = new()
        {
            Type = WeaponType.HeavyProjectile,
            Name = "Heavy Projectile",
            Description = "Slow but powerful",
            Damage = 35,
            FireRate = 0.7f,
            ProjectileSpeed = 350f,
            ProjectileCount = 1,
            ProjectileSize = 2f,
            Lifetime = 4f
        }
    };
    
    public static WeaponData GetWeapon(WeaponType type)
    {
        return _weapons.TryGetValue(type, out var weapon) ? weapon.Clone() : null;
    }
    
    public static List<WeaponData> GetAllWeapons()
    {
        var list = new List<WeaponData>();
        foreach (var weapon in _weapons.Values)
        {
            if (weapon.Type != WeaponType.BasicShot)
                list.Add(weapon.Clone());
        }
        return list;
    }
}
