using Godot;

namespace TopDownShooter.Combat;

public partial class Bullet : Area2D
{
    [Export] public float Speed { get; set; } = 800f;
    [Export] public int Damage { get; set; } = 1;
    [Export] public float Lifetime { get; set; } = 2f;
    [Export] public float KnockbackForce { get; set; } = 100f;
    
    private Vector2 _direction;
    private float _lifetimeTimer;
    private Node _owner;
    
    public void Initialize(Vector2 spawnPosition, Vector2 direction, Node owner)
    {
        Position = spawnPosition;
        _direction = direction.Normalized();
        _owner = owner;
        Rotation = _direction.Angle() + Mathf.DegToRad(90);
    }
    
    public override void _Ready()
    {
        _lifetimeTimer = Lifetime;
        BodyEntered += OnBodyEntered;
    }
    
    public override void _Process(double delta)
    {
        // Always decrement lifetime
        _lifetimeTimer -= (float)delta;
        
        // Force free if lifetime expired
        if (_lifetimeTimer <= 0)
        {
            SafeQueueFree();
            return;
        }
        
        // Move bullet
        Position += _direction * Speed * (float)delta;
        
        // Destroy if out of game bounds (3000x2000 map with some margin)
        if (Position.X < -1200 || Position.X > 4200 || Position.Y < -1200 || Position.Y > 3200)
        {
            SafeQueueFree();
            return;
        }
        
        // Safety: if bullet somehow gets very far from origin, destroy it
        if (Position.Length() > 10000)
        {
            SafeQueueFree();
        }
    }
    
    private void OnBodyEntered(Node body)
    {
        if (body == _owner) return;
        
        // Always free the bullet on impact, regardless of what was hit
        bool shouldDestroy = false;
        
        if (body.IsInGroup("Enemies"))
        {
            DamageSystem.ApplyDamage(body, Damage);
            
            if (body is CharacterBody2D character)
            {
                character.Velocity = _direction * KnockbackForce;
            }
            
            CreateHitEffect();
            shouldDestroy = true;
        }
        else if (body.GetType().Name.Contains("StaticBody") || body.GetType().Name.Contains("TileMap"))
        {
            CreateHitEffect();
            shouldDestroy = true;
        }
        
        if (shouldDestroy)
        {
            // Disconnect signal to prevent double-processing
            BodyEntered -= OnBodyEntered;
            SafeQueueFree();
        }
    }
    
    private void SafeQueueFree()
    {
        // Use correct Godot method name (snake_case)
        CallDeferred("queue_free");
    }
    
    private void CreateHitEffect()
    {
        // Create hit effect as sibling of bullet, not child
        var hit = new ColorRect
        {
            Size = new Vector2(8, 8),
            Color = new Color(1f, 0.8f, 0.2f, 0.8f)
        };
        
        // Add to current scene or root to avoid parent issues
        var scene = GetTree()?.CurrentScene;
        if (scene != null)
        {
            scene.AddChild(hit);
            hit.GlobalPosition = GlobalPosition;
            
            var tween = CreateTween();
            tween.BindNode(hit);
            tween.TweenProperty(hit, "scale", new Vector2(2f, 2f), 0.1f);
            tween.TweenProperty(hit, "color:a", 0f, 0.1f);
            tween.TweenCallback(Callable.From(() => 
            {
                if (IsInstanceValid(hit))
                    hit.QueueFree();
            }));
        }
        else
        {
            hit.QueueFree();
        }
    }
    
    public override void _ExitTree()
    {
        BodyEntered -= OnBodyEntered;
    }
}
