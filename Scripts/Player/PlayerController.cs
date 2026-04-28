using Godot;
using TopDownShooter.Core;
using TopDownShooter.Combat;

namespace TopDownShooter.Player;

public partial class PlayerController : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 400f;
    
    private Node2D _visual;
    private Camera2D _camera;
    private Health _health;
    private Weapons.WeaponManager _weaponManager;
    private Buffs.BuffManager _buffManager;
    private Node2D _weaponNode;
    
    public override void _Ready()
    {
        GD.Print("PlayerController _Ready - Player initialized!");
        
        _visual = GetNodeOrNull<Node2D>("Visual");
        _camera = GetNodeOrNull<Camera2D>("Camera2D");
        _weaponNode = GetNodeOrNull<Node2D>("Weapon");
        
        GD.Print($"Visual found: {_visual != null}, Camera found: {_camera != null}");
        
        _health = GetNodeOrNull<Health>("Health");
        if (_health == null)
        {
            _health = new Health { MaxHealth = 2 };
            _health.Name = "Health";
            AddChild(_health);
        }
        _health.OnDeath += OnDeath;
        
        // Setup WeaponManager
        _weaponManager = GetNodeOrNull<Weapons.WeaponManager>("WeaponManager");
        if (_weaponManager == null)
        {
            _weaponManager = new Weapons.WeaponManager();
            _weaponManager.Name = "WeaponManager";
            AddChild(_weaponManager);
        }
        
        // Setup BuffManager
        _buffManager = GetNodeOrNull<Buffs.BuffManager>("BuffManager");
        if (_buffManager == null)
        {
            _buffManager = new Buffs.BuffManager();
            _buffManager.Name = "BuffManager";
            AddChild(_buffManager);
        }
        
        ZIndex = 10;
        AddToGroup("Player");
    }
    
    public override void _PhysicsProcess(double delta)
    {
        HandleMovement();
        HandleRotation();
        HandleShooting();
        
        // Update weapon manager
        _weaponManager?.UpdateOrbitingOrbs(delta);
    }
    
    private void HandleMovement()
    {
        if (InputManager.Instance == null) return;
        Vector2 input = InputManager.Instance.MoveInput;
        
        // Apply buff multipliers
        float speedMult = _buffManager?.GetMoveSpeedMultiplier() ?? 1f;
        Velocity = input.Normalized() * Speed * speedMult;
        
        MoveAndSlide();
        
        // Clamp position to map boundaries after movement
        Position = new Vector2(
            Mathf.Clamp(Position.X, -900f, 2820f),
            Mathf.Clamp(Position.Y, -900f, 1980f)
        );
    }
    
    private void HandleRotation()
    {
        LookAt(GetGlobalMousePosition());
        Rotation += Mathf.DegToRad(90);
    }
    
    private void HandleShooting()
    {
        if (_weaponManager != null && InputManager.Instance != null && InputManager.Instance.IsShooting)
        {
            Vector2 muzzlePos = _weaponNode?.GlobalPosition ?? GlobalPosition;
            Vector2 aimDir = (GetGlobalMousePosition() - muzzlePos).Normalized();
            _weaponManager.TryFireAll(muzzlePos, aimDir, this);
        }
    }
    
    public void ApplyKnockback(Vector2 direction, float force)
    {
        Velocity = direction.Normalized() * force;
        MoveAndSlide();
    }
    
    private void OnDeath()
    {
        GameManager.Instance?.OnPlayerDeath();
        QueueFree();
    }
    
    public void TakeDamage(int damage, Vector2 knockbackDir = default)
    {
        _health?.TakeDamage(damage);
        
        if (knockbackDir != default)
        {
            ApplyKnockback(knockbackDir, 200f);
        }
        
        if (_camera != null)
        {
            var shaker = _camera.GetNodeOrNull<CameraShake>("CameraShake");
            shaker?.Shake(0.15f, 5f);
        }
    }
}
