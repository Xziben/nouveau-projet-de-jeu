using Godot;
using TopDownShooter.Combat;
using System;

namespace TopDownShooter.Enemy;

public enum EnemyState
{
    Idle,
    Chase,
    Attack
}

public enum EnemyType
{
    Melee,   // Rouge, standard
    Fast,    // Orange, rapide
    Tank,    // Gris, résistant
    Ranged   // Violet, distance
}

public partial class EnemyController : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 180f;
    [Export] public float DetectionRange { get; set; } = 400f;
    [Export] public float AttackRange { get; set; } = 50f;
    [Export] public float AttackCooldown { get; set; } = 1f;
    [Export] public int AttackDamage { get; set; } = 1;
    [Export] public EnemyType Type { get; set; } = EnemyType.Melee;
    
    public event Action OnDeath;
    
    private Node2D _visual;
    private Node2D _visualMelee;
    private Node2D _visualFast;
    private Node2D _visualTank;
    private Node2D _visualRanged;
    private Health _health;
    private Node2D _target;
    private EnemyState _currentState = EnemyState.Idle;
    
    private float _attackCooldownTimer;
    private bool _isDead;
    
    private const uint PlayerCollisionLayer = 4;

    public override void _Ready()
    {
        // Get all visual variants
        _visualMelee = GetNodeOrNull<Node2D>("VisualMelee");
        _visualFast = GetNodeOrNull<Node2D>("VisualFast");
        _visualTank = GetNodeOrNull<Node2D>("VisualTank");
        _visualRanged = GetNodeOrNull<Node2D>("VisualRanged");
        
        // Apply enemy type settings and activate correct visual
        ApplyEnemyType();
        
        _health = GetNodeOrNull<Health>("Health");
        if (_health == null)
        {
            _health = new Health { MaxHealth = 1 };
            _health.Name = "Health";
            AddChild(_health);
        }
        _health.OnDeath += Die;
        
        AddToGroup("Enemies");
        ZIndex = 5;
    }
    
    private void ApplyEnemyType()
    {
        // Hide all visuals first
        if (_visualMelee != null) _visualMelee.Visible = false;
        if (_visualFast != null) _visualFast.Visible = false;
        if (_visualTank != null) _visualTank.Visible = false;
        if (_visualRanged != null) _visualRanged.Visible = false;
        
        // Show correct visual and apply stats
        switch (Type)
        {
            case EnemyType.Melee:
                if (_visualMelee != null) _visualMelee.Visible = true;
                Speed = 180f;
                AttackDamage = 1;
                if (_health != null) _health.MaxHealth = 1;
                break;
                
            case EnemyType.Fast:
                if (_visualFast != null) _visualFast.Visible = true;
                Speed = 280f;
                AttackDamage = 1;
                if (_health != null) _health.MaxHealth = 1;
                // Change collision shape
                var shapeFast = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
                if (shapeFast != null)
                {
                    var rect = new RectangleShape2D();
                    rect.Size = new Vector2(20, 20);
                    shapeFast.Shape = rect;
                }
                break;
                
            case EnemyType.Tank:
                if (_visualTank != null) _visualTank.Visible = true;
                Speed = 100f;
                AttackDamage = 2;
                if (_health != null) _health.MaxHealth = 5;
                // Change collision shape
                var shapeTank = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
                if (shapeTank != null)
                {
                    var rect = new RectangleShape2D();
                    rect.Size = new Vector2(40, 40);
                    shapeTank.Shape = rect;
                }
                break;
                
            case EnemyType.Ranged:
                if (_visualRanged != null) _visualRanged.Visible = true;
                Speed = 150f;
                AttackDamage = 1;
                AttackRange = 200f;
                if (_health != null) _health.MaxHealth = 2;
                break;
        }
        
        // Set current visual reference
        _visual = Type switch
        {
            EnemyType.Melee => _visualMelee,
            EnemyType.Fast => _visualFast,
            EnemyType.Tank => _visualTank,
            EnemyType.Ranged => _visualRanged,
            _ => _visualMelee
        };
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead) return;
        
        FindTarget();
        UpdateState();
        
        switch (_currentState)
        {
            case EnemyState.Idle:
                IdleBehavior(delta);
                break;
            case EnemyState.Chase:
                ChaseBehavior(delta);
                break;
            case EnemyState.Attack:
                AttackBehavior(delta);
                break;
        }
        
        MoveAndSlide();
    }
    
    private void FindTarget()
    {
        if (_target != null && IsInstanceValid(_target)) return;
        
        var players = GetTree().GetNodesInGroup("Player");
        if (players.Count > 0)
        {
            _target = players[0] as Node2D;
        }
    }
    
    private void UpdateState()
    {
        if (_target == null || !IsInstanceValid(_target))
        {
            _currentState = EnemyState.Idle;
            return;
        }
        
        float distanceToTarget = GlobalPosition.DistanceTo(_target.GlobalPosition);
        
        if (distanceToTarget <= AttackRange)
        {
            _currentState = EnemyState.Attack;
        }
        else
        {
            // Always chase player once detected (roguelike style)
            _currentState = EnemyState.Chase;
        }
    }
    
    private void IdleBehavior(double delta)
    {
        Velocity = Velocity.MoveToward(Vector2.Zero, Speed * (float)delta);
    }
    
    private void ChaseBehavior(double delta)
    {
        if (_target == null) return;
        
        Vector2 dir = (_target.GlobalPosition - GlobalPosition).Normalized();
        Velocity = dir * Speed;
        
        LookAt(_target.GlobalPosition);
        Rotation += Mathf.DegToRad(90);
    }
    
    private void AttackBehavior(double delta)
    {
        if (_target == null) return;
        
        Velocity = Velocity.MoveToward(Vector2.Zero, Speed * (float)delta);
        
        LookAt(_target.GlobalPosition);
        Rotation += Mathf.DegToRad(90);
        
        if (_attackCooldownTimer <= 0)
        {
            PerformAttack();
            _attackCooldownTimer = AttackCooldown;
        }
        
        if (_attackCooldownTimer > 0)
        {
            _attackCooldownTimer -= (float)delta;
        }
    }
    
    private void PerformAttack()
    {
        if (_target is CharacterBody2D player)
        {
            var playerScript = player.GetScript().As<GodotObject>();
            
            var playerController = player as TopDownShooter.Player.PlayerController;
            if (playerController != null)
            {
                Vector2 knockbackDir = (player.GlobalPosition - GlobalPosition).Normalized();
                playerController.TakeDamage(AttackDamage, knockbackDir);
            }
            
            DamageSystem.ApplyDamage(player, AttackDamage);
        }
        
        ShowAttackEffect();
    }
    
    private void ShowAttackEffect()
    {
        var swing = new ColorRect
        {
            Size = new Vector2(20, 30),
            Position = new Vector2(-10, -35),
            Color = new Color(1f, 0.2f, 0.2f, 0.7f),
            Rotation = Mathf.DegToRad(15)
        };
        AddChild(swing);
        
        var tween = CreateTween();
        tween.TweenProperty(swing, "scale", new Vector2(1.5f, 1f), 0.1f);
        tween.TweenProperty(swing, "color:a", 0f, 0.1f);
        tween.TweenCallback(Callable.From(() => swing.QueueFree()));
    }
    
    private void Die()
    {
        if (_isDead) return;
        _isDead = true;
        
        OnDeath?.Invoke();
        
        var tween = CreateTween();
        tween.TweenProperty(this, "scale", Vector2.Zero, 0.2f);
        tween.TweenCallback(Callable.From(() => QueueFree()));
    }
}
