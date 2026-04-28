# ✨ FX GAMEPLAY — SPECIFICATIONS GODOT

## PRINCIPES

- **No sprites externes** : Uniquement Godot natif
- **Shapes simples** : Polygons, particles, ColorRect
- **Performance** : Max 50 particules par effet
- **Lisibilité** : Visible immédiatement

---

## 1. FX TIR / PROJECTILES

### 1.1 Muzzle Flash
**Trigger** : À chaque tir

**Implémentation** :
```csharp
// À attacher sur l'arme ou le joueur
public void CreateMuzzleFlash(Vector2 position, Vector2 direction)
{
    var flash = new Polygon2D
    {
        Polygon = new Vector2[] {
            new(0, -3), new(8, 0), new(0, 3)
        },
        Color = new Color(1f, 0.9f, 0.3f, 0.8f),
        Position = position,
        Rotation = direction.Angle()
    };
    
    GetTree().CurrentScene.AddChild(flash);
    
    // Fade out rapide
    var tween = CreateTween();
    tween.TweenProperty(flash, "modulate:a", 0f, 0.05f);
    tween.TweenCallback(Callable.From(() => flash.QueueFree()));
}
```

**Specs** :
- Durée : 0.05s
- Taille : 8x6px triangle
- Couleur : #e6d78b (or vif)

---

### 1.2 Trail Projectile
**Trigger** : En continu pendant vol

**Implémentation** :
```csharp
// Dans Bullet.cs ou projectile
public override void _Process(double delta)
{
    // Créer particule derrière le projectile
    if (_trailTimer <= 0)
    {
        CreateTrailParticle();
        _trailTimer = 0.02f; // Toutes les 20ms
    }
    _trailTimer -= (float)delta;
}

private void CreateTrailParticle()
{
    var particle = new ColorRect
    {
        Size = new Vector2(3, 3),
        Color = new Color(0.9f, 0.84f, 0.54f, 0.4f),
        GlobalPosition = GlobalPosition
    };
    
    GetTree().CurrentScene.AddChild(particle);
    
    var tween = CreateTween();
    tween.TweenProperty(particle, "modulate:a", 0f, 0.15f);
    tween.TweenCallback(Callable.From(() => particle.QueueFree()));
}
```

**Specs** :
- Particules : 3x3px
- Opacité : 0.4 → 0
- Durée : 0.15s
- Espacement : 2-3 pixels

---

### 1.3 Impact Projectile
**Trigger** : Collision mur/ennemi

**Implémentation** :
```csharp
public void CreateImpact(Vector2 position, Vector2 normal)
{
    // Flash
    var flash = new ColorRect
    {
        Size = new Vector2(8, 8),
        Color = new Color(1f, 0.9f, 0.4f, 0.9f),
        Position = position - new Vector2(4, 4)
    };
    GetTree().CurrentScene.AddChild(flash);
    
    var tween = CreateTween();
    tween.TweenProperty(flash, "scale", new Vector2(2, 2), 0.1f);
    tween.TweenProperty(flash, "modulate:a", 0f, 0.1f);
    tween.TweenCallback(Callable.From(() => flash.QueueFree()));
    
    // Sparks (3-4 petits pixels)
    for (int i = 0; i < 4; i++)
    {
        var spark = new ColorRect
        {
            Size = new Vector2(2, 2),
            Color = new Color(1f, 0.8f, 0.2f),
            Position = position
        };
        GetTree().CurrentScene.AddChild(spark);
        
        var dir = normal.Rotated((float)GD.RandRange(-0.5, 0.5));
        var tweens = CreateTween();
        tweens.TweenProperty(spark, "position", position + dir * 15, 0.15f);
        tweens.TweenProperty(spark, "modulate:a", 0f, 0.15f);
        tweens.TweenCallback(Callable.From(() => spark.QueueFree()));
    }
}
```

**Specs** :
- Flash : 8x8px, 0.1s
- Sparks : 4x pixels 2x2, dispersion 15px

---

## 2. FX COMBAT

### 2.1 Flash Dégâts Ennemi
**Trigger** : Ennemi touché

**Implémentation** :
```csharp
// Dans EnemyController ou Health
public void OnDamageTaken()
{
    // Sprite blanc temporaire
    var originalModulate = Modulate;
    Modulate = new Color(1f, 1f, 1f, 1f); // Blanc pur
    
    var tween = CreateTween();
    tween.TweenProperty(this, "modulate", originalModulate, 0.1f);
}
```

**Specs** :
- Durée : 0.1s
- Couleur : Blanc pur
- Easing : Instant → Fade

---

### 2.2 Nombres Flottants (Damage Numbers)
**Trigger** : Dégâts infligés

**Implémentation** :
```csharp
public void ShowDamageNumber(int damage, Vector2 position)
{
    var label = new Label
    {
        Text = damage.ToString(),
        Position = position,
        Modulate = new Color(1f, 0.3f, 0.2f)
    };
    label.AddThemeFontSizeOverride("font_size", 16);
    
    GetTree().CurrentScene.AddChild(label);
    
    var tween = CreateTween();
    tween.TweenProperty(label, "position", position + new Vector2(0, -20), 0.5f);
    tween.TweenProperty(label, "modulate:a", 0f, 0.5f);
    tween.TweenCallback(Callable.From(() => label.QueueFree()));
}
```

**Specs** :
- Police : 16px, blanc ou rouge
- Mouvement : Monte de 20px
- Durée : 0.5s

---

## 3. FX MORT ENNEMI

### 3.1 Burst Disparition
**Trigger** : Ennemi mort

**Implémentation** :
```csharp
public void CreateDeathBurst(Vector2 position, Color enemyColor)
{
    // 8 particules en cercle
    for (int i = 0; i < 8; i++)
    {
        var angle = (float)i / 8 * Mathf.Tau;
        var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        
        var particle = new ColorRect
        {
            Size = new Vector2(4, 4),
            Color = enemyColor,
            Position = position
        };
        
        GetTree().CurrentScene.AddChild(particle);
        
        var tween = CreateTween();
        tween.TweenProperty(particle, "position", position + dir * 25, 0.3f);
        tween.TweenProperty(particle, "modulate:a", 0f, 0.3f);
        tween.TweenCallback(Callable.From(() => particle.QueueFree()));
    }
}
```

**Specs** :
- Particules : 8x 4x4px
- Dispersion : 25px
- Durée : 0.3s
- Couleur : Celle de l'ennemi

---

### 3.2 Sang (Tache Persistante)
**Trigger** : Mort (optionnel, limité)

**Implémentation** :
```csharp
public void CreateBloodSplat(Vector2 position)
{
    // Limiter à 20 taches max
    if (GetTree().GetNodesInGroup("BloodSplat").Length >= 20)
        return;
    
    var blood = new Polygon2D
    {
        Polygon = new Vector2[] {
            new(-6, -2), new(0, -6), new(6, -2), 
            new(4, 4), new(0, 6), new(-4, 4)
        },
        Color = new Color(0.545, 0.149, 0.208, 0.7f),
        Position = position,
        ZIndex = -5 // Sous les entités
    };
    blood.AddToGroup("BloodSplat");
    
    GetTree().CurrentScene.AddChild(blood);
    
    // Fade out après 5s
    var tween = CreateTween();
    tween.TweenInterval(5.0f);
    tween.TweenProperty(blood, "modulate:a", 0f, 2.0f);
    tween.TweenCallback(Callable.From(() => blood.QueueFree()));
}
```

**Specs** :
- Forme : Polygone irrégulier 12x12px
- Opacité : 0.7
- Durée vie : 7s (5s + fade 2s)
- Limite : 20 max pour performance

---

## 4. FX XP / LOOT

### 4.1 Orbe XP
**Déjà implémenté** : Voir `@PlaceholderAssets/FX/XPOrb.tscn`

---

### 4.2 Aspiration XP
**Trigger** : Orbe proche du joueur

**Implémentation** :
```csharp
// Dans XPOrb.cs
public override void _Process(double delta)
{
    if (_targetPlayer != null)
    {
        float dist = GlobalPosition.DistanceTo(_targetPlayer.GlobalPosition);
        if (dist < AttractionRange)
        {
            // Trail vers joueur
            if (_trailTimer <= 0)
            {
                CreateAttractTrail();
                _trailTimer = 0.05f;
            }
            // ... mouvement
        }
    }
}

private void CreateAttractTrail()
{
    var trail = new ColorRect
    {
        Size = new Vector2(2, 2),
        Color = new Color(0.29f, 0.435f, 0.647f, 0.3f),
        Position = GlobalPosition
    };
    GetTree().CurrentScene.AddChild(trail);
    
    var tween = CreateTween();
    tween.TweenProperty(trail, "modulate:a", 0f, 0.2f);
    tween.TweenCallback(Callable.From(() => trail.QueueFree()));
}
```

---

### 4.3 Pickup XP
**Trigger** : Orbe collectée

**Implémentation** :
```csharp
public void CreatePickupEffect(Vector2 position)
{
    // Flash central
    var flash = new ColorRect
    {
        Size = new Vector2(16, 16),
        Position = position - new Vector2(8, 8),
        Color = new Color(0.29f, 0.435f, 0.647f, 0.8f)
    };
    GetTree().CurrentScene.AddChild(flash);
    
    var tween = CreateTween();
    tween.TweenProperty(flash, "scale", new Vector2(2, 2), 0.2f);
    tween.TweenProperty(flash, "modulate:a", 0f, 0.2f);
    tween.TweenCallback(Callable.From(() => flash.QueueFree()));
    
    // Halo sur joueur
    var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
    if (player != null)
    {
        var halo = new ColorRect
        {
            Size = new Vector2(40, 40),
            Position = player.Position - new Vector2(20, 20),
            Color = new Color(0.29f, 0.435f, 0.647f, 0.3f)
        };
        // ... fade out
    }
}
```

---

## 5. FX LEVEL UP

### 5.1 Flash Global
**Trigger** : Level up

**Implémentation** :
```csharp
// Dans UpgradeSystem ou PlayerXP
public void CreateLevelUpEffect()
{
    // Overlay blanc semi-transparent
    var overlay = new ColorRect
    {
        Size = new Vector2(1920, 1080),
        Color = new Color(0.29f, 0.435f, 0.647f, 0.3f),
        ProcessMode = ProcessModeEnum.Always
    };
    GetTree().Root.AddChild(overlay);
    
    var tween = CreateTween();
    tween.TweenProperty(overlay, "modulate:a", 0f, 0.3f);
    tween.TweenCallback(Callable.From(() => overlay.QueueFree()));
}
```

---

### 5.2 Aura Joueur
**Trigger** : Pendant level up selection

**Implémentation** :
```csharp
// Aura pulsante autour du joueur
var aura = new Polygon2D
{
    Polygon = GenerateCircle(30, 16),
    Color = new Color(0.29f, 0.435f, 0.647f, 0.2f)
};

var tween = CreateTween();
tween.SetLoops();
tween.TweenProperty(aura, "scale", new Vector2(1.2f, 1.2f), 0.5f);
tween.TweenProperty(aura, "scale", new Vector2(1f, 1f), 0.5f);
```

---

## 6. CAMERA FEEDBACK

### 6.1 Screen Shake
**Trigger** : Tir, impact, explosion

**Implémentation** :
```csharp
// CameraShake.cs (attacher sur Camera2D)
public partial class CameraShake : Node
{
    private float _shakeIntensity = 0f;
    private float _shakeDuration = 0f;
    private Camera2D _camera;
    private Vector2 _originalPosition;
    
    public override void _Ready()
    {
        _camera = GetParent<Camera2D>();
    }
    
    public void Shake(float intensity, float duration)
    {
        _shakeIntensity = intensity;
        _shakeDuration = duration;
        _originalPosition = _camera.Position;
    }
    
    public override void _Process(double delta)
    {
        if (_shakeDuration > 0)
        {
            _shakeDuration -= (float)delta;
            var offset = new Vector2(
                (float)GD.RandRange(-1, 1),
                (float)GD.RandRange(-1, 1)
            ) * _shakeIntensity;
            _camera.Position = _originalPosition + offset;
        }
        else
        {
            _camera.Position = _originalPosition;
        }
    }
}
```

**Specs** :
- Tir : Intensité 1.0, Durée 0.05s
- Impact : Intensité 2.0, Durée 0.1s
- Mort ennemi : Intensité 3.0, Durée 0.15s

---

## 7. UTILITAIRES

### Génération Polygone Cercle
```csharp
public static Vector2[] GenerateCircle(float radius, int segments)
{
    var points = new Vector2[segments];
    for (int i = 0; i < segments; i++)
    {
        float angle = (float)i / segments * Mathf.Tau;
        points[i] = new Vector2(
            Mathf.Cos(angle) * radius,
            Mathf.Sin(angle) * radius
        );
    }
    return points;
}
```

---

## 8. CHECKLIST FX

### Combat
- [ ] Muzzle flash
- [ ] Projectile trail
- [ ] Impact flash + sparks
- [ ] Enemy damage flash
- [ ] Damage numbers

### Destruction
- [ ] Death burst particles
- [ ] Blood splat (optional)

### Collectibles
- [ ] XP orb visual
- [ ] Attraction trail
- [ ] Pickup flash

### Progression
- [ ] Level up flash
- [ ] Player aura

### Camera
- [ ] Screen shake system

---

*FX 100% Godot natif — Pas de sprites requis*
