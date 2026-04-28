using Godot;
using System;
using TopDownShooter.Player;

namespace TopDownShooter.FX;

public partial class FXManager : Node
{
    public static FXManager Instance { get; private set; }
    
    private const int MAX_BLOOD_SPLATS = 20;
    
    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
    }
    
    // ========== PROJECTILE FX ==========
    
    public void CreateMuzzleFlash(Vector2 position, Vector2 direction)
    {
        var flash = new Polygon2D
        {
            Polygon = new Vector2[] { new(0, -3), new(8, 0), new(0, 3) },
            Color = new Color(1f, 0.9f, 0.3f, 0.8f),
            Position = position,
            Rotation = direction.Angle()
        };
        
        GetTree().CurrentScene?.AddChild(flash);
        
        var tween = CreateTween();
        tween.TweenProperty(flash, "modulate:a", 0f, 0.05f);
        tween.TweenCallback(Callable.From(() => flash?.QueueFree()));
    }
    
    public void CreateImpact(Vector2 position, Vector2 normal)
    {
        // Flash
        var flash = new ColorRect
        {
            Size = new Vector2(8, 8),
            Color = new Color(1f, 0.9f, 0.4f, 0.9f),
            Position = position - new Vector2(4, 4)
        };
        GetTree().CurrentScene?.AddChild(flash);
        
        var tween = CreateTween();
        tween.TweenProperty(flash, "scale", new Vector2(2, 2), 0.1f);
        tween.TweenProperty(flash, "modulate:a", 0f, 0.1f);
        tween.TweenCallback(Callable.From(() => flash?.QueueFree()));
        
        // Sparks
        for (int i = 0; i < 4; i++)
        {
            var spark = new ColorRect
            {
                Size = new Vector2(2, 2),
                Color = new Color(1f, 0.8f, 0.2f),
                Position = position
            };
            GetTree().CurrentScene?.AddChild(spark);
            
            var dir = normal.Rotated((float)GD.RandRange(-0.5, 0.5));
            var tweens = CreateTween();
            tweens.TweenProperty(spark, "position", position + dir * 15, 0.15f);
            tweens.TweenProperty(spark, "modulate:a", 0f, 0.15f);
            tweens.TweenCallback(Callable.From(() => spark?.QueueFree()));
        }
    }
    
    public void CreateProjectileTrail(Vector2 position, Color color)
    {
        var particle = new ColorRect
        {
            Size = new Vector2(3, 3),
            Color = new Color(color.R, color.G, color.B, 0.4f),
            Position = position
        };
        
        GetTree().CurrentScene?.AddChild(particle);
        
        var tween = CreateTween();
        tween.TweenProperty(particle, "modulate:a", 0f, 0.15f);
        tween.TweenCallback(Callable.From(() => particle?.QueueFree()));
    }
    
    // ========== COMBAT FX ==========
    
    public void CreateDamageFlash(Node2D target)
    {
        if (target == null) return;
        
        var originalModulate = target.Modulate;
        target.Modulate = new Color(1f, 1f, 1f, 1f);
        
        var tween = CreateTween();
        tween.TweenProperty(target, "modulate", originalModulate, 0.1f);
    }
    
    public void ShowDamageNumber(int damage, Vector2 position)
    {
        var label = new Label
        {
            Text = damage.ToString(),
            Position = position,
            Modulate = new Color(1f, 0.3f, 0.2f),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        label.AddThemeFontSizeOverride("font_size", 16);
        
        GetTree().CurrentScene?.AddChild(label);
        
        var tween = CreateTween();
        tween.TweenProperty(label, "position", position + new Vector2(0, -20), 0.5f);
        tween.TweenProperty(label, "modulate:a", 0f, 0.5f);
        tween.TweenCallback(Callable.From(() => label?.QueueFree()));
    }
    
    // ========== DEATH FX ==========
    
    public void CreateDeathBurst(Vector2 position, Color enemyColor)
    {
        // 8 particles in circle
        for (int i = 0; i < 8; i++)
        {
            float angle = (float)i / 8 * Mathf.Tau;
            var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            
            var particle = new ColorRect
            {
                Size = new Vector2(4, 4),
                Color = enemyColor,
                Position = position
            };
            
            GetTree().CurrentScene?.AddChild(particle);
            
            var tween = CreateTween();
            tween.TweenProperty(particle, "position", position + dir * 25, 0.3f);
            tween.TweenProperty(particle, "modulate:a", 0f, 0.3f);
            tween.TweenCallback(Callable.From(() => particle?.QueueFree()));
        }
    }
    
    public void CreateBloodSplat(Vector2 position)
    {
        // Limit blood splats
        if (GetTree().GetNodesInGroup("BloodSplat").Count >= MAX_BLOOD_SPLATS)
            return;
        
        var blood = new Polygon2D
        {
            Polygon = new Vector2[] {
                new(-6, -2), new(0, -6), new(6, -2), 
                new(4, 4), new(0, 6), new(-4, 4)
            },
            Color = new Color(0.545f, 0.149f, 0.208f, 0.7f),
            Position = position,
            ZIndex = -5
        };
        blood.AddToGroup("BloodSplat");
        
        GetTree().CurrentScene?.AddChild(blood);
        
        var tween = CreateTween();
        tween.TweenInterval(5.0f);
        tween.TweenProperty(blood, "modulate:a", 0f, 2.0f);
        tween.TweenCallback(Callable.From(() => blood?.QueueFree()));
    }
    
    // ========== XP FX ==========
    
    public void CreateXPPickupEffect(Vector2 position)
    {
        // Flash
        var flash = new ColorRect
        {
            Size = new Vector2(16, 16),
            Position = position - new Vector2(8, 8),
            Color = new Color(0.29f, 0.435f, 0.647f, 0.8f)
        };
        GetTree().CurrentScene?.AddChild(flash);
        
        var tween = CreateTween();
        tween.TweenProperty(flash, "scale", new Vector2(2, 2), 0.2f);
        tween.TweenProperty(flash, "modulate:a", 0f, 0.2f);
        tween.TweenCallback(Callable.From(() => flash?.QueueFree()));
    }
    
    public void CreateXPTrail(Vector2 position)
    {
        var trail = new ColorRect
        {
            Size = new Vector2(2, 2),
            Color = new Color(0.29f, 0.435f, 0.647f, 0.3f),
            Position = position
        };
        GetTree().CurrentScene?.AddChild(trail);
        
        var tween = CreateTween();
        tween.TweenProperty(trail, "modulate:a", 0f, 0.2f);
        tween.TweenCallback(Callable.From(() => trail?.QueueFree()));
    }
    
    // ========== LEVEL UP FX ==========
    
    public void CreateLevelUpEffect()
    {
        var overlay = new ColorRect
        {
            Size = new Vector2(1920, 1080),
            Color = new Color(0.29f, 0.435f, 0.647f, 0.3f),
            ProcessMode = ProcessModeEnum.Always
        };
        GetTree().Root.AddChild(overlay);
        
        var tween = CreateTween();
        tween.TweenProperty(overlay, "modulate:a", 0f, 0.3f);
        tween.TweenCallback(Callable.From(() => overlay?.QueueFree()));
    }
    
    // ========== SCREEN SHAKE ==========
    
    public void ShakeCamera(float intensity, float duration)
    {
        var camera = GetTree().GetFirstNodeInGroup("Player")?.GetNodeOrNull<Camera2D>("Camera2D");
        if (camera == null) return;
        
        var shaker = camera.GetNodeOrNull<CameraShake>("CameraShake");
        shaker?.Shake(intensity, duration);
    }
}
