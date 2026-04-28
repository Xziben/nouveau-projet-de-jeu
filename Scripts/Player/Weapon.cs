using Godot;
using TopDownShooter.Combat;

namespace TopDownShooter.Player;

public partial class Weapon : Node2D
{
    [Export] public int Damage { get; set; } = 1;
    [Export] public float FireRate { get; set; } = 0.15f;
    [Export] public float BulletSpeed { get; set; } = 800f;
    [Export] public float KnockbackForce { get; set; } = 100f;
    [Export] public PackedScene BulletScene { get; set; }
    
    private float _fireCooldown;
    private Node2D _muzzle;
    private Node _bulletContainer;
    
    public override void _Ready()
    {
        _muzzle = GetNodeOrNull<Node2D>("Muzzle") ?? this;
        
        _bulletContainer = GetNodeOrNull("/root/MainRogue/Bullets");
        if (_bulletContainer == null)
        {
            _bulletContainer = GetTree().Root.GetNodeOrNull("MainRogue")?.GetNodeOrNull("Bullets");
        }
        
        if (BulletScene == null)
        {
            BulletScene = GD.Load<PackedScene>("res://Scenes/Bullet.tscn");
        }
    }
    
    public override void _Process(double delta)
    {
        if (_fireCooldown > 0)
        {
            _fireCooldown -= (float)delta;
        }
    }
    
    public bool TryShoot()
    {
        if (_fireCooldown > 0) return false;
        
        Fire();
        _fireCooldown = FireRate;
        return true;
    }
    
    private void Fire()
    {
        if (BulletScene == null) return;
        
        Vector2 muzzlePos = _muzzle.GlobalPosition;
        Vector2 aimDir = (_muzzle.GlobalTransform.BasisXform(Vector2.Up)).Normalized();
        
        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.Initialize(muzzlePos, aimDir, GetParent());
        bullet.Damage = Damage;
        bullet.Speed = BulletSpeed;
        bullet.KnockbackForce = KnockbackForce;
        
        _bulletContainer.AddChild(bullet);
        
        ShowMuzzleFlash();
    }
    
    private void ShowMuzzleFlash()
    {
        var flash = new ColorRect
        {
            Size = new Vector2(8, 8),
            Position = new Vector2(-4, -12),
            Color = new Color(1f, 1f, 0.5f, 0.9f),
            Rotation = Mathf.DegToRad(45)
        };
        AddChild(flash);
        
        var tween = CreateTween();
        tween.TweenProperty(flash, "color:a", 0f, 0.05f);
        tween.TweenCallback(Callable.From(() => flash.QueueFree()));
    }
}
