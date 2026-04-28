using Godot;
using TopDownShooter.Player;

namespace TopDownShooter.World;

public partial class XPOrb : Area2D
{
    [Export] public int XPValue { get; set; } = 10;
    [Export] public float AttractionRange { get; set; } = 150f;
    [Export] public float AttractionSpeed { get; set; } = 300f;
    [Export] public float Lifetime { get; set; } = 30f;
    
    private Node2D _targetPlayer;
    private float _lifetimeTimer;
    private bool _isAttracting;
    
    private Polygon2D _visual;
    private Polygon2D _glow;
    private CollisionShape2D _collision;
    
    public override void _Ready()
    {
        _lifetimeTimer = Lifetime;
        BodyEntered += OnBodyEntered;
        
        // Create visuals and collision (defer adding collision to avoid physics timing issues)
        CreateVisuals();
        CallDeferred(nameof(AddCollisionDeferred));
        
        // Animation
        var tween = CreateTween();
        tween.SetLoops();
        tween.TweenProperty(_visual, "scale", new Vector2(1.2f, 1.2f), 0.5f);
        tween.TweenProperty(_visual, "scale", new Vector2(1f, 1f), 0.5f);
    }
    
    private void CreateVisuals()
    {
        // Visual
        _visual = new Polygon2D
        {
            Polygon = new Vector2[] { new(0, -8), new(6, 0), new(0, 8), new(-6, 0) },
            Color = new Color(0.4f, 0.8f, 1f, 0.9f)
        };
        AddChild(_visual);
        
        // Glow
        _glow = new Polygon2D
        {
            Polygon = new Vector2[] { new(0, -10), new(8, 0), new(0, 10), new(-8, 0) },
            Color = new Color(0.4f, 0.8f, 1f, 0.3f),
            Scale = new Vector2(1.5f, 1.5f)
        };
        AddChild(_glow);
    }
    
    private void AddCollisionDeferred()
    {
        // Collision - add deferred to avoid physics timing issues
        _collision = new CollisionShape2D
        {
            Shape = new CircleShape2D { Radius = 10f }
        };
        AddChild(_collision);
    }
    
    public override void _Process(double delta)
    {
        _lifetimeTimer -= (float)delta;
        if (_lifetimeTimer <= 0)
        {
            FadeAndDestroy();
            return;
        }
        
        // Check for player in attraction range
        if (_targetPlayer == null || !IsInstanceValid(_targetPlayer))
        {
            var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
            if (player != null)
            {
                _targetPlayer = player;
            }
        }
        
        if (_targetPlayer != null)
        {
            float distance = GlobalPosition.DistanceTo(_targetPlayer.GlobalPosition);
            if (distance < AttractionRange)
            {
                Vector2 dir = (_targetPlayer.GlobalPosition - GlobalPosition).Normalized();
                Position += dir * AttractionSpeed * (float)delta;
            }
        }
    }
    
    private void OnBodyEntered(Node body)
    {
        if (body.IsInGroup("Player"))
        {
            var playerXP = body.GetNodeOrNull<PlayerXP>("PlayerXP");
            if (playerXP != null)
            {
                playerXP.GainXP(XPValue);
            }
            QueueFree();
        }
    }
    
    private void FadeAndDestroy()
    {
        var tween = CreateTween();
        tween.TweenProperty(this, "modulate:a", 0f, 0.5f);
        tween.TweenCallback(Callable.From(() => QueueFree()));
    }
}
