# 🎨 SPECIFICATIONS ASSETS GAMEPLAY — PIXEL ART 16-BIT

## 📐 CONVENTIONS

- **Format** : PNG transparent (alpha)
- **Taille** : Voir specs individuelles
- **Palette** : Indexée 16 couleurs (utiliser palette master)
- **Export** : Sans compression, 1x scale (pas de HD)

---

## 1. JOUEUR (Player)

### Fichier : `Sprites/Characters/Player/player_base.png`
**Taille** : 32x32 pixels  
**Frames** : 1 (idle statique pour MVP)

### Blueprint ASCII
```
        ██
       ████
      ██████
     ████████
    ██░░████░░██
    ██░░████░░██
    ████████████
    ████████████
    ████████████
    ████████████
    ████████████
    ████████████
    ████████████
    ████████████
    ████████████
      ██  ██
      ██  ██
```

### Description détaillée
**Silhouette** : Forme humaine reconnaissable, légèrement vue de haut

**Couleurs (5 max)** :
| Couleur | Hex | Usage |
|---------|-----|-------|
| #4a6fa5 | Bleu armure | Corps principal |
| #7da3c9 | Bleu clair | Highlights armure |
| #2d1b2e | Violet foncé | Ombres armure |
| #d4c5b9 | Blanc cassé | Visage/mains |
| #b8a66b | Or | Détails/épaulettes |

**Formes** :
- **Corps** : Rectangle 16x12px centré, épaules larges
- **Tête** : Carré 10x10px, casque avec visière sombre
- **Armes** : Pistolet visible à droite (10x6px)
- **Jambes** : 2 rectangles 4x8px séparés

**Points clés** :
- [ ] Cape qui dépasse légèrement (triangle 8px derrière)
- [ ] Silhouette unique (pas de confusion avec ennemis)
- [ ] Yeux/clignotant optionnel (2 pixels blancs)

---

## 2. ENNEMIS (4 Types)

### 2.1 MELEE BASIQUE (Crawler)
**Fichier** : `Sprites/Characters/Enemies/enemy_melee.png`  
**Taille** : 24x24 pixels

#### Blueprint
```
      ██████
     ██░░░░██
    ██░░██░░██
    ██░░██░░██
    ████████████
    ████████████
    ████████████
    ████████████
    ██  ████  ██
    ██  ████  ██
```

**Couleurs** :
| Hex | Usage |
|-----|-------|
| #8b2635 | Peau/chair mutante |
| #c23d55 | Highlights chair |
| #2a2a2a | Gris (armes os/clous) |
| #3d5c3d | Vêtements déchirés |

**Traits** :
- Tête massive (50% du sprite)
- Mâchoire proéminente (3px)
- Bras longs pendant (2px sous le corps)
- Posture courbée (menaçante)

---

### 2.2 RAPIDE (Hound/Stalker)
**Fichier** : `Sprites/Characters/Enemies/enemy_fast.png`  
**Taille** : 20x20 pixels

#### Blueprint
```
      ████
     ██░░██
     ██░░██
    ████████
    ████████
   ██████████
    ██ ██ ██
   ██  ██  ██
```

**Couleurs** :
| Hex | Usage |
|-----|-------|
| #d46a2f | Orange brûlé (peau bizarre) |
| #e6955a | Highlights |
| #2a1f1a | Marron foncé (griffes) |

**Traits** :
- Forme basse (allongée)
- 4 pattes visibles (6px chacune)
- Queue en arrière (pointe 4px)
- Oreilles pointues (2px haut)

---

### 2.3 TANK (Brute)
**Fichier** : `Sprites/Characters/Enemies/enemy_tank.png`  
**Taille** : 40x40 pixels

#### Blueprint
```
     ████████████
    ██░░░░░░░░░░██
   ██░░██░░██░░██
   ██░░██░░██░░██
  ██████████████████
  ██████████████████
  ██████████████████
  ██████████████████
  ██████████████████
  ██████████████████
    ████    ████
    ████    ████
```

**Couleurs** :
| Hex | Usage |
|-----|-------|
| #3d3d3d | Gris pierre (peau) |
| #5d5d5d | Highlights |
| #8b4513 | Rouille (plaques armure) |
| #b8a66b | Or terni (détail rare) |

**Traits** :
- 1.5x plus large que haut
- Épaules massives
- Petite tête (proportion brute)
- Bras jusqu'aux genoux
- Pattern "roche/cassure" sur peau

---

### 2.4 RANGED (Cultist)
**Fichier** : `Sprites/Characters/Enemies/enemy_ranged.png`  
**Taille** : 24x24 pixels

#### Blueprint
```
       ████
      ██░░██
     █░░██░░█
     █░░██░░█
    ██████████
    ██░░░░░░██
    ██████████
    ██████████
    ██  ██  ██
    ████  ████
```

**Couleurs** :
| Hex | Usage |
|-----|-------|
| #2d1b2e | Violet (robe) |
| #4a6fa5 | Bleu (magie/glow) |
| #d4c5b9 | Blanc (masque/visage) |
| #8b2635 | Rouge (sacrifice/sang) |

**Traits** :
- Capuche pointue (6px haut)
- Mains qui brillent (bleues)
- Cape qui flotte (4px largeur)
- Staff/bâton visible (droite)

---

## 3. PROJECTILES

### 3.1 STANDARD (Bullet)
**Fichier** : `Sprites/Projectiles/bullet_standard.png`  
**Taille** : 12x8 pixels

#### Blueprint
```
  ████████
 ██████████
 ██████████
  ████████
```

**Couleurs** :
- #e6d78b (Or/Jaune vif) — projectile
- #ffffff (Blanc) — centre lumineux 2px
- #d46a2f (Orange) — trail optionnel

**Forme** : Ovale allongé, directionnel (pointe avant)

---

### 3.2 RAPIDE (Speed Shot)
**Fichier** : `Sprites/Projectiles/bullet_fast.png`  
**Taille** : 20x6 pixels

#### Blueprint
```
    ████████████████████
   ██████████████████████
    ████████████████████
```

**Couleurs** :
- #d4c5b9 (Blanc cassé) — corps
- #7da3c9 (Bleu clair) — aura/trail
- Trailing pixels (2px derrière)

**Forme** : Trait long avec queue de comète

---

### 3.3 LENT PUISSANT (Heavy Shot)
**Fichier** : `Sprites/Projectiles/bullet_heavy.png`  
**Taille** : 16x16 pixels

#### Blueprint
```
    ████████
   ████████████
  ████████████████
  ████████████████
  ████████████████
   ████████████
    ████████
```

**Couleurs** :
- #c23d55 (Rouge) — core
- #8b2635 (Rouge sombre) — ombre
- #d46a2f (Orange) — pulsation

**Forme** : Sphère avec pulsation interne (anneaux concentriques)

---

## 4. XP / LOOT

### 4.1 ORBE XP
**Fichier** : `Sprites/FX/xp_orb.png`  
**Taille** : 12x12 pixels

#### Blueprint
```
    ████
   ████████
  ██████████
  ██████████
   ████████
    ████
```

**Couleurs** :
- #4a6fa5 (Bleu magie) — centre
- #7da3c9 (Bleu clair) — highlights
- #d4c5b9 (Blanc) — reflet 2px

**Effet** : Légère pulsation interne (2 frames optionnelles)

**Animation** (si faite) :
- Frame 1 : Diamant compact
- Frame 2 : Diamand légèrement plus grand (14x14)
- Frame 3 : Retour frame 1

---

### 4.2 EFFET PICKUP
**Fichier** : `Sprites/FX/pickup_effect.png`  
**Taille** : 32x32 pixels (spriteheet 4 frames)

#### Description
- Flash blanc central (8x8px)
- Anneaux qui s'échappent (4 cercles concentriques)
- 4 frames d'animation
- Disparition en 0.2s

**Couleurs** :
- #ffffff (Blanc) — flash
- #4a6fa5 (Bleu) — halo
- Transparent → fade out

---

## 5. UI ICONS

### 5.1 ARMES (4 icônes)
**Format** : 16x16 pixels chacune  
**Fichiers** : `Sprites/UI/Icons/weapon_*.png`

#### 5.1.1 PROJECTILE STANDARD (weapon_projectile.png)
```
   ████
  ██████
  ██████
   ████
```
- **Couleur** : #e6d78b (Or)
- **Forme** : Ovale vertical (balle)

#### 5.1.2 TIR RAPIDE (weapon_rapid.png)
```
  ██  ██
  ██  ██
  ██  ██
  ██  ██
```
- **Couleur** : #d46a2f (Orange)
- **Forme** : Deux traits parallèles

#### 5.1.3 SHOTGUN (weapon_shotgun.png)
```
 ██ ████ ██
 ██████████
  ████████
   ██████
```
- **Couleur** : #8b4513 (Rouille) + #e6d78b (Or canon)
- **Forme** : Double canon évasé

#### 5.1.4 LASER / PERFORANT (weapon_laser.png)
```
    ██
   ████
  ██████
 ████████
  ██████
   ████
    ██
```
- **Couleur** : #c23d55 (Rouge vif)
- **Forme** : Diamand/Losange (rayon concentré)

---

### 5.2 BUFFS (4 icônes)
**Format** : 16x16 pixels chacune  
**Fichiers** : `Sprites/UI/Icons/buff_*.png`

#### 5.2.1 VITESSE (buff_speed.png)
```
 ████
   ████
     ████
       ████
```
- **Couleur** : #7da3c9 (Bleu clair)
- **Forme** : Flèche diagonale bas-droite

#### 5.2.2 DÉGÂTS (buff_damage.png)
```
    ██
  ██████
██████████
  ██████
    ██
```
- **Couleur** : #c23d55 (Rouge)
- **Forme** : Épée/Flamme pointue

#### 5.2.3 RÉSISTANCE (buff_armor.png)
```
  ████████
 ████████████
 ████████████
  ████████
```
- **Couleur** : #5d5d5d (Gris métal)
- **Forme** : Bouclier hexagonal

#### 5.2.4 MULTI-PROJECTILES (buff_multi.png)
```
  ██  ██  ██
  ██  ██  ██
  ██  ██  ██
```
- **Couleur** : #e6d78b (Or)
- **Forme** : 3 traits verticaux parallèles

---

## 6. STRUCTURE DE DOSSIERS

```
Assets/
└── Sprites/
    ├── Characters/
    │   ├── Player/
    │   │   └── player_base.png
    │   └── Enemies/
    │       ├── enemy_melee.png
    │       ├── enemy_fast.png
    │       ├── enemy_tank.png
    │       └── enemy_ranged.png
    ├── Projectiles/
    │   ├── bullet_standard.png
    │   ├── bullet_fast.png
    │   └── bullet_heavy.png
    ├── FX/
    │   ├── xp_orb.png
    │   └── pickup_effect.png
    └── UI/
        └── Icons/
            ├── weapon_projectile.png
            ├── weapon_rapid.png
            ├── weapon_shotgun.png
            ├── weapon_laser.png
            ├── buff_speed.png
            ├── buff_damage.png
            ├── buff_armor.png
            └── buff_multi.png
```

---

## 7. CHECKLIST DE PRODUCTION

### Phase 1 — Joueur
- [ ] Player base 32x32
- [ ] 5 couleurs maximum
- [ ] Silhouette testée sur fond sombre
- [ ] Silhouette testée sur fond clair

### Phase 2 — Ennemis
- [ ] 4 sprites créés
- [ ] Tailles respectées (24x24, 20x20, 40x40, 24x24)
- [ ] Différenciation immédiate
- [ ] Couleurs distinctes par type

### Phase 3 — Projectiles
- [ ] 3 types créés
- [ ] Lisibles en mouvement
- [ ] Contraste avec tous les fonds

### Phase 4 — XP
- [ ] Orbe 12x12
- [ ] Effet pickup

### Phase 5 — UI
- [ ] 4 icônes armes
- [ ] 4 icônes buffs
- [ ] Lisibles en 16x16
- [ ] Différenciation couleur + forme

---

## 8. PALETTES RÉCAPITULATIVES

### Joueur
```
Armure :    #4a6fa5 → #7da3c9 → #2d1b2e
Peau :      #d4c5b9
Détails :   #b8a66b
```

### Ennemis
```
Melee :     #8b2635 → #c23d55
Rapide :    #d46a2f → #e6955a
Tank :      #3d3d3d → #5d5d5d
Ranged :    #2d1b2e → #4a6fa5
```

### Projectiles
```
Standard :  #e6d78b
Rapide :    #d4c5b9 → #7da3c9
Heavy :     #c23d55 → #8b2635
```

### FX & UI
```
XP :        #4a6fa5 → #7da3c9
Buffs :     #7da3c9, #c23d55, #5d5d5d, #e6d78b
Armes :     #e6d78b, #d46a2f, #8b4513, #c23d55
```

---

## 9. RÈGLES ABSOLUES

1. **Pas d'anti-aliasing** — Pixels nets uniquement
2. **Pas de dégradés smooth** — Dégradés en steps de 2-3 couleurs max
3. **Silhouette lisible** — Reconnaissance en 0.2s
4. **Contraste minimum 30%** entre sprite et background
5. **Pixels "chauds"** — Pas de gris boueux, choisir des couleurs
6. **Consistance** — Tous les sprites "vivent" dans le même monde

---

*Spécifications prêtes pour production — Version 1.0*
