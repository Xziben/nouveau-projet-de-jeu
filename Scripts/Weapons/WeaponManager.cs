using Godot;
using System.Collections.Generic;
using System.Linq;
using TopDownShooter.Buffs;

namespace TopDownShooter.Weapons;

public partial class WeaponManager : Node
{
    public const int MaxWeaponSlots = 4;
    
    private List<WeaponData> _equippedWeapons = new();
    private float[] _fireCooldowns;
    private int _burstCounters;
    private float _burstTimer;
    private bool _isBursting;
    private WeaponData _currentBurstWeapon;
    
    public IReadOnlyList<WeaponData> EquippedWeapons => _equippedWeapons;
    
    public override void _Ready()
    {
        _fireCooldowns = new float[MaxWeaponSlots];
        
        // Start with Basic Shot
        var basic = WeaponDatabase.GetWeapon(WeaponType.BasicShot);
        if (basic != null)
        {
            _equippedWeapons.Add(basic);
        }
    }
    
    public override void _Process(double delta)
    {
        // Update cooldowns
        for (int i = 0; i < _fireCooldowns.Length; i++)
        {
            if (_fireCooldowns[i] > 0)
                _fireCooldowns[i] -= (float)delta;
        }
        
        // Handle burst fire
        if (_isBursting && _currentBurstWeapon != null)
        {
            _burstTimer -= (float)delta;
            if (_burstTimer <= 0)
            {
                FireProjectile(_currentBurstWeapon);
                _burstCounters--;
                
                if (_burstCounters > 0)
                {
                    _burstTimer = _currentBurstWeapon.BurstDelay;
                }
                else
                {
                    _isBursting = false;
                    _currentBurstWeapon = null;
                }
            }
        }
        
        // Update orbiting orbs
        UpdateOrbitingOrbs(delta);
    }
    
    public void TryFireAll(Vector2 position, Vector2 aimDirection, Node2D owner)
    {
        for (int i = 0; i < _equippedWeapons.Count; i++)
        {
            if (_fireCooldowns[i] <= 0 && !_isBursting)
            {
                var weapon = _equippedWeapons[i];
                
                if (weapon.BurstCount > 1)
                {
                    // Start burst
                    _isBursting = true;
                    _currentBurstWeapon = weapon;
                    _burstCounters = weapon.BurstCount;
                    _burstTimer = 0;
                    _fireCooldowns[i] = weapon.FireRate;
                }
                else
                {
                    FireWeapon(weapon, position, aimDirection, owner);
                    _fireCooldowns[i] = weapon.FireRate;
                }
            }
        }
    }
    
    private void FireWeapon(WeaponData weapon, Vector2 position, Vector2 aimDirection, Node2D owner)
    {
        if (weapon.IsMelee)
        {
            FireMelee(weapon, position, owner);
        }
        else if (weapon.ProjectileCount == 1)
        {
            FireProjectile(weapon, position, aimDirection, owner);
        }
        else
        {
            // Multiple projectiles with spread
            float startAngle = -weapon.SpreadAngle / 2;
            float angleStep = weapon.SpreadAngle / (weapon.ProjectileCount - 1);
            
            for (int i = 0; i < weapon.ProjectileCount; i++)
            {
                float angle = startAngle + (angleStep * i);
                var rotatedDir = aimDirection.Rotated(Mathf.DegToRad(angle));
                FireProjectile(weapon, position, rotatedDir, owner);
            }
        }
    }
    
    private void FireProjectile(WeaponData weapon, Vector2 position, Vector2 direction, Node2D owner)
    {
        var bulletScene = GD.Load<PackedScene>("res://Scenes/Bullet.tscn");
        if (bulletScene == null) return;
        
        var bullet = bulletScene.Instantiate<Combat.Bullet>();
        if (bullet == null) return;
        
        bullet.Initialize(position, direction, owner);
        bullet.Damage = Mathf.FloorToInt(weapon.Damage);
        bullet.Speed = weapon.ProjectileSpeed;
        bullet.Lifetime = weapon.Lifetime;
        
        // Apply size modifier
        bullet.Scale = Vector2.One * weapon.ProjectileSize;
        
        // Get buff multipliers
        var buffManager = owner.GetNodeOrNull<BuffManager>("BuffManager");
        if (buffManager != null)
        {
            bullet.Damage = Mathf.FloorToInt(bullet.Damage * buffManager.GetDamageMultiplier());
            bullet.Speed *= buffManager.GetProjectileSpeedMultiplier();
            bullet.Scale *= buffManager.GetProjectileSizeMultiplier();
        }
        
        // Find bullets container - try multiple paths
        Node bulletsContainer = null;
        
        // Try MainRogue/Bullets
        var mainRogue = GetTree().Root.GetNodeOrNull("MainRogue");
        if (mainRogue != null)
        {
            bulletsContainer = mainRogue.GetNodeOrNull("Bullets");
        }
        
        // Fallback to current scene
        if (bulletsContainer == null)
        {
            bulletsContainer = GetTree().CurrentScene;
        }
        
        // Add bullet to container
        if (bulletsContainer != null)
        {
            bulletsContainer.AddChild(bullet);
        }
        else
        {
            // Last resort: add to root
            GetTree().Root.AddChild(bullet);
        }
    }
    
    private void FireProjectile(WeaponData weapon)
    {
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player == null) return;
        
        var weaponNode = player.GetNodeOrNull<Node2D>("Weapon");
        if (weaponNode == null) return;
        
        Vector2 pos = weaponNode.GlobalPosition;
        Vector2 dir = (player.GetGlobalMousePosition() - pos).Normalized();
        
        FireProjectile(weapon, pos, dir, player);
    }
    
    private void FireMelee(WeaponData weapon, Vector2 position, Node2D owner)
    {
        // Melee attack logic - check for enemies in range
        var spaceState = owner.GetWorld2D().DirectSpaceState;
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = new CircleShape2D { Radius = weapon.MeleeRange },
            Transform = new Transform2D(0, position),
            CollisionMask = 2 // Enemies layer
        };
        
        var results = spaceState.IntersectShape(query);
        foreach (var result in results)
        {
            if (result["collider"].AsGodotObject() is Node node && node.IsInGroup("Enemies"))
            {
                Combat.DamageSystem.ApplyDamage(node, Mathf.FloorToInt(weapon.Damage));
                
                if (weapon.ExplosionRadius > 0)
                {
                    // AOE explosion
                    CreateExplosionEffect(position, weapon.ExplosionRadius);
                    
                    // Damage all enemies in explosion radius
                    var explosionQuery = new PhysicsShapeQueryParameters2D
                    {
                        Shape = new CircleShape2D { Radius = weapon.ExplosionRadius },
                        Transform = new Transform2D(0, position),
                        CollisionMask = 2
                    };
                    var explosionResults = spaceState.IntersectShape(explosionQuery);
                    foreach (var expResult in explosionResults)
                    {
                        if (expResult["collider"].AsGodotObject() is Node expNode && expNode.IsInGroup("Enemies"))
                        {
                            Combat.DamageSystem.ApplyDamage(expNode, Mathf.FloorToInt(weapon.Damage * 0.5f));
                        }
                    }
                }
            }
        }
        
        CreateMeleeEffect(position, weapon);
    }
    
    private void CreateMeleeEffect(Vector2 position, WeaponData weapon)
    {
        var effect = new ColorRect
        {
            Size = new Vector2(weapon.MeleeRange * 2, weapon.MeleeRange * 2),
            Position = new Vector2(-weapon.MeleeRange, -weapon.MeleeRange),
            Color = new Color(1f, 0.5f, 0f, 0.3f)
        };
        
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player != null)
        {
            player.AddChild(effect);
            
            var tween = CreateTween();
            tween.TweenProperty(effect, "color:a", 0f, 0.2f);
            tween.TweenCallback(Callable.From(() => effect.QueueFree()));
        }
    }
    
    private void CreateExplosionEffect(Vector2 position, float radius)
    {
        var explosion = new ColorRect
        {
            Size = new Vector2(radius * 2, radius * 2),
            Position = new Vector2(-radius, -radius),
            Color = new Color(1f, 0.3f, 0f, 0.5f)
        };
        
        GetTree().Root.AddChild(explosion);
        explosion.GlobalPosition = position;
        
        var tween = CreateTween();
        tween.TweenProperty(explosion, "scale", new Vector2(1.5f, 1.5f), 0.3f);
        tween.TweenProperty(explosion, "color:a", 0f, 0.3f);
        tween.TweenCallback(Callable.From(() => explosion.QueueFree()));
    }
    
    public void UpdateOrbitingOrbs(double delta)
    {
        // Find orbiting weapons and update their position
        var player = GetTree()?.GetFirstNodeInGroup("Player") as Node2D;
        if (player == null) return;
        
        float baseAngle = (float)Time.GetTimeDictFromSystem()["second"] + (float)Time.GetTicksMsec() / 1000f;
        
        foreach (var weapon in _equippedWeapons.Where(w => w.OrbitRadius > 0))
        {
            // Orbiting logic handled visually or via separate orb nodes
            // This is a placeholder for actual orbiting projectile logic
        }
    }
    
    public bool TryAddWeapon(WeaponType type)
    {
        // Check if already equipped
        var existing = _equippedWeapons.FirstOrDefault(w => w.Type == type);
        if (existing != null)
        {
            // Level up existing
            if (existing.Level < existing.MaxLevel)
            {
                existing.LevelUp();
                GD.Print($"Weapon {existing.Name} leveled up to {existing.Level}!");
                return true;
            }
            return false;
        }
        
        // Add new if slots available
        if (_equippedWeapons.Count < MaxWeaponSlots)
        {
            var newWeapon = WeaponDatabase.GetWeapon(type);
            if (newWeapon != null)
            {
                _equippedWeapons.Add(newWeapon);
                GD.Print($"New weapon equipped: {newWeapon.Name}");
                return true;
            }
        }
        
        return false; // Slots full
    }
    
    public bool HasWeapon(WeaponType type)
    {
        return _equippedWeapons.Any(w => w.Type == type);
    }
    
    public int GetWeaponLevel(WeaponType type)
    {
        var weapon = _equippedWeapons.FirstOrDefault(w => w.Type == type);
        return weapon?.Level ?? 0;
    }
}
