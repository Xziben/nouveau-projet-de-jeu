# 🗺️ TILESETS PLACEHOLDERS — SPECIFICATIONS GODOT

## STRUCTURE DE TILESETS

### Organisation
```
PlaceholderAssets/
└── Tilesets/
    ├── ForestVillage/          (Biome principal)
    │   ├── GroundTiles.tscn
    │   ├── WallTiles.tscn
    │   └── Decorations.tscn
    ├── Cemetery/
    │   └── ...
    ├── Desert/
    │   └── ...
    └── Urban/
        └── ...
```

---

## 1. 🌲 FOREST VILLAGE (Biome Principal)

### Palette
```
Sol herbe :      #3d5c3d → #4a6a4a
Sol terre :      #5d4a3d → #6b584a
Sol pierre :     #5d5d5d → #6a6a6a
Mur bois :       #4a3d2e → #5d4a3d
Mur pierre :     #4a4a4a → #5d5d5d
Toit tuile :     #5d3d2e → #6b4a3d
Eau :            #2e4a5d (opacité 0.7)
```

### Tiles Requis (16x16px)

#### Sols (Autotile 16 tiles)
| ID | Type | Couleur | Description |
|----|------|---------|-------------|
| 0 | Herbe clair | #4a6a4a | Sol de base |
| 1 | Herbe foncé | #3d5c3d | Variante |
| 2 | Herbe fleurie | #4a6a4a + #5d3d2e | Herbe + fleurs rouges |
| 3 | Terre | #5d4a3d | Chemin |
| 4 | Terre pierreuse | #6b584a | Transition |
| 5-15 | Transitions | Mix | Coins et bordures |

#### Murs (16x32px vertical)
| ID | Type | Couleur | Collision |
|----|------|---------|-----------|
| 0 | Mur pierre | #4a4a4a | Oui |
| 1 | Mur pierre fissuré | #4a4a4a + #3d3d3d | Oui |
| 2 | Mur bois | #4a3d2e | Oui |
| 3 | Mur bois moisi | #3d5c3d sur #4a3d2e | Oui |

#### Décors (16x16px)
| ID | Élément | Taille | Couleur |
|----|---------|--------|---------|
| 0 | Caillou | 16x16 | #5d5d5d |
| 1 | Herbe haute | 16x16 | #2e4a2e |
| 2 | Champignon | 16x16 | #5d3d2e + #d4c5b9 |
| 3 | Racine | 16x16 | #4a3d2e |
| 4 | Buisson | 16x16 | #3d5c3d |
| 5 | Fleurs mortes | 16x16 | #5d4a3d |

### Visual Placeholder — Ground Tile
```
[gd_scene format=3]

[node name="GroundGrass" type="Node2D"]

[node name="Base" type="ColorRect"]
offset_right = 16.0
offset_bottom = 16.0
color = Color(0.239, 0.357, 0.239, 1)

[node name="Detail1" type="ColorRect"]
offset_left = 2.0
offset_top = 2.0
offset_right = 5.0
offset_bottom = 5.0
color = Color(0.29, 0.416, 0.29, 1)

[node name="Detail2" type="ColorRect"]
offset_left = 10.0
offset_top = 8.0
offset_right = 13.0
offset_bottom = 12.0
color = Color(0.275, 0.392, 0.275, 1)
```

---

## 2. ⚰️ CIMETIÈRE

### Palette
```
Sol terre noire : #2a2a2a → #3d3d3d
Pierre tombale :  #4a4a4a → #5d5d5d
Mousse :          #2e3d2e → #3d5c3d
Brouillard :      #4a6fa5 (opacité 0.2)
Tombe ouverte :   #2d1b2e (profondeur)
```

### Tiles Spécifiques
| ID | Élément | Description |
|----|---------|-------------|
| 0 | Sol terre noire | Base sombre |
| 1 | Pierre plate | Tombe basse |
| 2 | Croix rouillée | #5d4a3d |
| 3 | Tombe inclinée | #4a4a4a |
| 4 | Terre remuée | #3d2e2e |
| 5 | Os émergeant | #d4c5b9 sur #2a2a2a |

---

## 3. 🏜️ DÉSERT

### Palette
```
Sable clair :  #c2a67c → #d4b88e
Sable foncé :  #a68b6a → #b89d7c
Roche :        #7d6651 → #8f7863
Oasis :        #2e5d4a (végétation)
Squelette :    #d4c5b9
```

### Tiles Spécifiques
| ID | Élément | Description |
|----|---------|-------------|
| 0 | Sable ondulé | Lignes ondulées |
| 1 | Dune base | Transition haute |
| 2 | Roche tranchante | #7d6651 pointue |
| 3 | Squelette | #d4c5b9 forme allongée |
| 4 | Cactus mort | #3d2e1e |
| 5 | Oasis | #2e5d4a + #2e4a5d (eau) |

---

## 4. 🏙️ URBAIN DÉLABRÉ

### Palette
```
Béton :        #4a4a4a → #5d5d5d
Brique :       #5d3d3d → #6b4a4a
Graffiti :     #c23d55 / #4a6fa5 / #5c8a3d
Asphalte :     #2e2e2e → #3d3d3d
Néon cassé :   #4a6fa5 (glow)
Rouille :      #5d3d2e
```

### Tiles Spécifiques
| ID | Élément | Description |
|----|---------|-------------|
| 0 | Asphalte fissuré | Lignes #3d3d3d |
| 1 | Mur béton | #4a4a4a lisse |
| 2 | Mur brique | Pattern 8x8 |
| 3 | Échafaudage | #5d4a3d lignes |
| 4 | Poutre métal | #5d5d5d |
| 5 | Graffiti rouge | #c23d55 forme abstraite |
| 6 | Flaque huile | #2e2e2e + reflets |
| 7 | Débris | Pixels épars #5d5d5d |

---

## 5. STRUCTURE GODOT TILEMAP

### Configuration TileSet
```
TileSet
├── Physics Layer 0 (Solide)
│   └── Murs, obstacles
├── Physics Layer 1 (Zone)
│   └── Eau, lave, zones dangereuses
├── Navigation Layer
│   └── Sols walkables
└── Custom Data
    ├── biome (string)
    ├── damage_per_second (float)
    └── walk_speed_mod (float)
```

### Collision Categories
```
Collision Layer 1 : World/Environment
Collision Layer 2 : Enemies
Collision Layer 3 : Player
Collision Layer 4 : Projectiles
```

---

## 6. PLACEHOLDER IMPLEMENTATION

### Exemple : Forest Village Ground
```gdscript
# Script pour générer visuel procédural
# Attaché à chaque tile ou utilisé comme référence

# Couleurs base
const COLOR_GRASS_LIGHT = Color(0.29, 0.416, 0.29)
const COLOR_GRASS_DARK = Color(0.239, 0.357, 0.239)
const COLOR_DIRT = Color(0.365, 0.29, 0.239)

func generate_grass_tile(variant: int) -> Node2D:
    var tile = Node2D.new()
    var base = ColorRect.new()
    base.size = Vector2(16, 16)
    
    match variant:
        0: base.color = COLOR_GRASS_LIGHT
        1: base.color = COLOR_GRASS_DARK
        2: # With flowers
            base.color = COLOR_GRASS_LIGHT
            var flower = ColorRect.new()
            flower.size = Vector2(2, 2)
            flower.color = Color(0.365, 0.239, 0.184)
            flower.position = Vector2(8, 8)
            tile.add_child(flower)
    
    tile.add_child(base)
    return tile
```

### Alternatives Placeholders
1. **ColorRect simple** : Un rectangle de couleur (minimum viable)
2. **Multi-ColorRect** : 2-3 rectangles pour détails (recommandé)
3. **Polygon2D** : Formes géométriques complexes
4. **Placeholder Texture** : Gradient procédural

---

## 7. PIPELINE REMPLACEMENT PNG

### Structure Cible
```
Assets/
└── Sprites/
    └── Tilesets/
        ├── Forest/
        │   ├── ground_grass.png (256x256 = 16x16 tiles)
        │   ├── ground_dirt.png
        │   ├── walls_stone.png
        │   └── decorations.png
        ├── Cemetery/
        └── ...
```

### Migration Steps
1. **Créer sprites** en respectant grille 16x16
2. **Importer dans Godot** (Auto slice 16x16)
3. **Remplacer ColorRect** par Sprite2D/TextureRect
4. **Conserver collisions** (déjà définies)
5. **Conserver navigation** (déjà définie)

---

## 8. CHECKLIST TILESET

### Forest Village (MVP)
- [ ] 4 tiles sol herbe (variants)
- [ ] 4 tiles sol terre (chemin)
- [ ] 4 tiles mur pierre
- [ ] 4 tiles mur bois
- [ ] 4 tiles toit
- [ ] 8 tiles décors (cailloux, herbes, etc.)

### Configuration
- [ ] TileMap créée
- [ ] TileSet configuré
- [ ] Physics layers définis
- [ ] Navigation setup
- [ ] Collision mask configuré

---

*Prêt pour intégration Godot TileMap*
