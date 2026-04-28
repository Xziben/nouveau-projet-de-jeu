# 🔧 GUIDE INTÉGRATION — PLACEHOLDERS → SCÈNES GODOT

## 📁 STRUCTURE DES ASSETS

Les placeholders sont organisés dans :
```
PlaceholderAssets/
├── Player/
│   └── PlayerVisual.tscn          # Sprite joueur 32x32
├── Enemies/
│   ├── EnemyMeleeVisual.tscn    # 24x24
│   ├── EnemyFastVisual.tscn     # 20x20
│   ├── EnemyTankVisual.tscn     # 40x40
│   └── EnemyRangedVisual.tscn    # 24x24
├── Projectiles/
│   ├── BulletStandard.tscn      # 12x8
│   ├── BulletFast.tscn          # 20x6
│   └── BulletHeavy.tscn         # 16x16
├── FX/
│   └── XPOrb.tscn               # 12x12
└── UI/
    ├── WeaponIcons.tscn         # 4 armes 16x16
    └── BuffIcons.tscn           # 4 buffs 16x16
```

---

## 🎮 INTÉGRATION PLAYER

### Scène actuelle : `Player.tscn`

**Remplacer le visuel actuel** :
```gdscript
# Dans PlayerController.cs ou directement dans .tscn

# SUPPRIMER l'ancien Node2D "Visual" existant
# AJOUTER instance de PlayerVisual.tscn

# Dans le code :
public override void _Ready()
{
    // ... existing code ...
    
    // Charger visuel
    var visualScene = GD.Load<PackedScene>("res://PlaceholderAssets/Player/PlayerVisual.tscn");
    var visual = visualScene.Instantiate<Node2D>();
    visual.Name = "Visual";
    AddChild(visual);
    
    // Garder référence pour rotation
    _visual = visual;
}
```

**OU directement dans le .tscn** :
```
[node name="Visual" parent="." instance=ExtResource("xxxxx")]
```

---

## 👹 INTÉGRATION ENNEMIS

### Scène : `Enemy.tscn`

**Modifier pour supporter types différents** :
```csharp
// EnemyController.cs
[Export] public EnemyType Type { get; set; } = EnemyType.Melee;

public enum EnemyType
{
    Melee,
    Fast,
    Tank,
    Ranged
}

public override void _Ready()
{
    // ... existing code ...
    
    // Charger visuel selon type
    string visualPath = Type switch
    {
        EnemyType.Melee => "res://PlaceholderAssets/Enemies/EnemyMeleeVisual.tscn",
        EnemyType.Fast => "res://PlaceholderAssets/Enemies/EnemyFastVisual.tscn",
        EnemyType.Tank => "res://PlaceholderAssets/Enemies/EnemyTankVisual.tscn",
        EnemyType.Ranged => "res://PlaceholderAssets/Enemies/EnemyRangedVisual.tscn",
        _ => "res://PlaceholderAssets/Enemies/EnemyMeleeVisual.tscn"
    };
    
    var visualScene = GD.Load<PackedScene>(visualPath);
    var visual = visualScene.Instantiate<Node2D>();
    visual.Name = "Visual";
    
    // Ajuster stats selon type
    ApplyStatsByType();
    
    AddChild(visual);
}

private void ApplyStatsByType()
{
    switch (Type)
    {
        case EnemyType.Fast:
            Speed *= 1.5f;
            Health.MaxHealth = 1;
            break;
        case EnemyType.Tank:
            Speed *= 0.6f;
            Health.MaxHealth = 5;
            break;
        case EnemyType.Ranged:
            AttackRange = 200f;
            break;
    }
}
```

---

## 💥 INTÉGRATION PROJECTILES

### Scène : `Bullet.tscn`

**Remplacer visuel** :
```csharp
// Bullet.cs
[Export] public BulletType Type { get; set; } = BulletType.Standard;

public enum BulletType
{
    Standard,
    Fast,
    Heavy
}

public override void _Ready()
{
    // ... existing code ...
    
    // Charger visuel
    string visualPath = Type switch
    {
        BulletType.Standard => "res://PlaceholderAssets/Projectiles/BulletStandard.tscn",
        BulletType.Fast => "res://PlaceholderAssets/Projectiles/BulletFast.tscn",
        BulletType.Heavy => "res://PlaceholderAssets/Projectiles/BulletHeavy.tscn",
        _ => "res://PlaceholderAssets/Projectiles/BulletStandard.tscn"
    };
    
    var visualScene = GD.Load<PackedScene>(visualPath);
    var visual = visualScene.Instantiate<Node2D>();
    
    // Supprimer ancien visuel si existe
    var oldVisual = GetNodeOrNull<Node2D>("Visual");
    oldVisual?.QueueFree();
    
    visual.Name = "Visual";
    AddChild(visual);
}
```

---

## 🌟 INTÉGRATION XP

### Scène : `XPOrb.tscn` (existante)

**Remplacer visuel** :
```csharp
// Dans _Ready()
var visualScene = GD.Load<PackedScene>("res://PlaceholderAssets/FX/XPOrb.tscn");
var visual = visualScene.Instantiate<Node2D>();
visual.Name = "Visual";
AddChild(visual);
```

---

## 🎨 INTÉGRATION UI

### HUD Armes/Buffs

**BuildHUD.cs** — Remplacer ColorRect génériques :
```csharp
// Charger icônes
private void UpdateWeaponDisplay(int slot, WeaponData weapon)
{
    // Supprimer ancien
    var oldIcon = _weaponSlots[slot].GetNodeOrNull<Node2D>("Icon");
    oldIcon?.QueueFree();
    
    // Charger nouveau
    var iconsScene = GD.Load<PackedScene>("res://PlaceholderAssets/UI/WeaponIcons.tscn");
    var icons = iconsScene.Instantiate<Node2D>();
    
    // Positionner l'icône spécifique
    Node2D targetIcon = weapon.Type switch
    {
        WeaponType.Standard => icons.GetNode<Node2D>("WeaponProjectile"),
        WeaponType.Rapid => icons.GetNode<Node2D>("WeaponRapid"),
        WeaponType.Shotgun => icons.GetNode<Node2D>("WeaponShotgun"),
        WeaponType.Laser => icons.GetNode<Node2D>("WeaponLaser"),
        _ => icons.GetNode<Node2D>("WeaponProjectile")
    };
    
    // Détacher et attacher au slot
    targetIcon.Reparent(_weaponSlots[slot]);
    targetIcon.Position = new Vector2(25, 25); // Centre 50x50
    targetIcon.Name = "Icon";
    
    // Cleanup
    icons.QueueFree();
}
```

**Alternative plus simple** — Créer scène intermédiaire :
```
UI/
├── WeaponIconSingle.tscn    # Une arme isolée
└── BuffIconSingle.tscn      # Un buff isolé
```

---

## 🗺️ INTÉGRATION TILESETS

### Créer TileSet Godot

**Étapes** :
1. Ouvrir `MainRogue.tscn`
2. Ajouter **TileMap** node
3. Créer **TileSet** resource
4. Ajouter **Physics Layer** (solide)
5. Ajouter **Navigation Layer**

**Placeholder tiles** (ColorRect simples) :
```
[node name="TileMap" type="TileMap" parent="Map"]
tile_set = SubResource("TileSet_forest")
format = 2
layer_0/name = "Ground"
layer_0/tile_data = PackedInt32Array(...)
```

**Créer atlas de placeholders** :
```csharp
// Script de génération (optionnel)
// OU créer manuellement dans l'éditeur
```

---

## ✨ INTÉGRATION FX

### FX Manager (Singleton)

Créer `FXManager.cs` :
```csharp
// Autoload / Singleton
public partial class FXManager : Node
{
    public static FXManager Instance { get; private set; }
    
    public override void _Ready()
    {
        Instance = this;
    }
    
    public void CreateMuzzleFlash(Vector2 pos, Vector2 dir)
    {
        // Implémentation du FX
        var flash = new Polygon2D { ... };
        GetTree().CurrentScene.AddChild(flash);
    }
    
    public void CreateImpact(Vector2 pos) { ... }
    public void CreateDeathBurst(Vector2 pos, Color color) { ... }
    public void ShowDamageNumber(int damage, Vector2 pos) { ... }
}
```

**Utilisation dans le code** :
```csharp
// Quand on tire
FXManager.Instance?.CreateMuzzleFlash(muzzlePos, aimDir);

// Quand on touche
FXManager.Instance?.CreateImpact(collisionPoint);

// Quand ennemi meurt
FXManager.Instance?.CreateDeathBurst(enemyPos, enemyColor);
```

---

## 🔧 CHECKLIST INTÉGRATION

### Phase 1 : Core
- [ ] Player.tscn → PlayerVisual.tscn
- [ ] Enemy.tscn → 4 variants visuels
- [ ] Bullet.tscn → 3 variants
- [ ] XPOrb.tscn → XPOrb placeholder

### Phase 2 : UI
- [ ] BuildHUD.cs → Weapon icons
- [ ] BuildHUD.cs → Buff icons
- [ ] UpgradeSystem.cs → Card icons

### Phase 3 : Map
- [ ] TileMap créé
- [ ] TileSet configuré
- [ ] Physics layers ok
- [ ] 4 biomes définis (minimum Forest)

### Phase 4 : FX
- [ ] FXManager singleton
- [ ] Muzzle flash
- [ ] Impact
- [ ] Death burst
- [ ] Damage numbers
- [ ] Screen shake

---

## 📝 EXEMPLE COMPLET : Mise à jour Player.tscn

### Étape 1 : Supprimer ancien visuel
```
# Dans Player.tscn, supprimer :
[node name="Visual" type="Node2D" parent="."]
├── Body (Polygon2D)
├── Detail (Polygon2D)
├── Gun (Polygon2D)
└── GunDetail (Polygon2D)
```

### Étape 2 : Ajouter placeholder
```
# Ajouter dans [ext_resource] :
[ext_resource type="PackedScene" path="res://PlaceholderAssets/Player/PlayerVisual.tscn" id="xx_visual"]

# Remplacer section Visual par :
[node name="Visual" parent="." instance=ExtResource("xx_visual")]
```

### Étape 3 : Mettre à jour script (si nécessaire)
```csharp
// PlayerController.cs
public override void _Ready()
{
    // ...
    _visual = GetNode<Node2D>("Visual");
    // ...
}
```

---

## 🎯 RÉSULTAT ATTENDU

Après intégration complète :
- ✅ Joueur : Silhouette bleue 32x32 reconnaissable
- ✅ Ennemis : 4 types distincts (rouge, orange, gris, violet)
- ✅ Projectiles : 3 variants visuels différents
- ✅ UI : Icônes cohérentes 16x16
- ✅ FX : Tous les effets visuels présents
- ✅ Map : Tileset fonctionnel avec placeholders

**Jeu immédiatement lisible et cohérent visuellement !**

---

*Guide prêt — Commencer par Player → Enemy → Projectiles → UI*
