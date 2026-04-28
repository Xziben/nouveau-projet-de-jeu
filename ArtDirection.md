# 🎨 DIRECTION ARTISTIQUE — PIXEL ART 16-BIT DARK FANTASY

## 1. IDENTITÉ VISUELLE GLOBALE

### Ambiance
- **Thème** : Dark fantasy brutale, monde en déclin, survie oppressante
- **Mood** : Sombre mais lisible, violent mais stylisé
- **Références** : Blasphemous (atmosphère), Hyper Light Drifter (lisibilité), Hotline Miami (clarté gameplay)

### Style de Formes
- **Silhouettes fortes** : Reconnaissance immédiate des entités
- **Contraste élevé** : Pas de gris boueux, on choisit des couleurs avec intention
- **Simplification stylisée** : Pas de détails parasites, chaque pixel a un rôle
- **Lignes épurées** : Éviter le bruit visuel, privilégier la lisibilité

---

## 2. PALETTE DE COULEURS MAÎTRES

### Palette Base (16 couleurs core)
```
Fond sombre      : #1a1c2c (bleu-noir profond)
Fond mid         : #2d1b2e (violet sombre)
Fond clair       : #3d2b3d (violet-gris)

Terre sombre     : #2a2a2a (gris-charbon)
Terre mid        : #3d3d3d (gris-pierre)
Terre clair      : #5d5d5d (gris-ciment)

Rouge sang       : #8b2635 (sang coagulé)
Rouge vif        : #c23d55 (sang frais)
Orange danger    : #d46a2f (feu/lave)

Vert maladif     : #3d5c3d (moisissure)
Vert toxique     : #5c8a3d (pus/toxine)

Or ancien        : #b8a66b (or terni)
Or vif           : #e6d78b (or pur)

Bleu magie       : #4a6fa5 (magie arcane)
Bleu glace       : #7da3c9 (froid)

Blanc cassé      : #d4c5b9 (os/papyrus)
Noir pur         : #0d0d0d (ombres profondes)
```

### Règles d'Application
- **Maximum 4-5 couleurs par sprite** (hors transparence)
- **Ne jamais mélanger plus de 2 familles de couleurs** sur un même sprite
- **Contraste minimal 30%** entre plan premier et arrière-plan
- **Éviter le noir pur (#000000)** — utiliser #1a1c2c pour les ombres

---

## 3. BIOMES ET UNIVERS

### 🏚️ VILLAGE ABANDONNÉ (Biome Principal)
**Ambiance** : Désolation, nature reprenant ses droits, ruines humaines

**Palette** :
- Fonds : #2d1b2e → #3d2b3d (violets délavés)
- Végétation : #3d5c3d → #5c8a3d (verts maladifs)
- Structures : #3d3d3d → #5d5d5d (pierres grises)
- Détails : #b8a66b (or terni sur ruines)

**Éléments caractéristiques** :
- Toits effondrés en tuiles brunes
- Murs fissurés avec lierre mort
- Puits à sec, poutres pourries
- Herbes hautes, arbres noueux
- Brouillard bas (effet visuel subtil)

---

### 💀 CIMETIÈRE SOMBRE
**Ambiance** : Mort, décomposition, présences surnaturelles

**Palette** :
- Fonds : #1a1c2c → #2d1b2e (très sombre)
- Pierres tombales : #3d3d3d → #5d5d5d
- Herbe morte : #2a2d2a → #3d403d
- Magie nécromantique : #4a6fa5 (bleu spectral)

**Éléments caractéristiques** :
- Tombes inclinées, croix rouillées
- Brumes épaisses
- Lueurs bleues fantomatiques
- Racines exposées, terre remuée

---

### 🏜️ DÉSERT HOSTILE
**Ambiance** : Aridité extrême, chaleur oppressante, danger omniprésent

**Palette** :
- Sable : #8b7355 → #a68b6a (ocres brûlés)
- Ciel : #d46a2f → #e6955a (crépuscule perpétuel)
- Roches : #5d4037 → #8b5a3c (bruns terreux)
- Ombres : #2a1f1a (brun-noir)

**Éléments caractéristiques** :
- Dunes angulaires, rochers tranchants
- Squelettes d'animaux
- Ruines enfouies
- Vents de sable (particules)

---

### 🏭 ZONES URBAINES DÉLABRÉES
**Ambiance** : Décrépitude industrielle, chaos, structures instables

**Palette** :
- Béton : #3d3d3d → #5d5d5d
- Rouille : #8b4513 → #a0522d
- Graffitis : #c23d55, #4a6fa5 (touches de couleur rares)
- Néons cassés : #7da3c9 (bleu électrique faible)

**Éléments caractéristiques** :
- Immeubles écroulés
- Échafaudages branlants
- Câbles pendants
- Flaques d'huile/radioactives (lueurs vertes)

---

## 4. RÈGLES DE PRODUCTION D'ASSETS

### 📐 SPÉCIFICATIONS TECHNIQUES

| Type | Taille | Format | Couleurs max |
|------|--------|--------|--------------|
| Joueur | 24x24 ou 32x32 | PNG | 5-6 |
| Ennemis standard | 24x24 | PNG | 4-5 |
| Boss/Ennemis elite | 48x48 | PNG | 6-8 |
| Projectiles | 8x8 à 16x16 | PNG | 3-4 |
| Tilesets | 16x16 par tile | PNG | 8-10 |
| Icônes UI | 16x16 à 32x32 | PNG | 4-5 |
| FX (explosions, etc) | 32x32 à 64x64 | PNG animé/frames | 4-6 |

### 🎭 SPRITES PERSONNAGES

**Lecteur** :
- Silhouette reconnaissable instantanément
- Cape/manteau pour mouvement visuel
- Arme visible (feedback tir)
- Yeux/clignotant pour vie (feedback dégâts)

**Règles** :
- **Pivot central** : Centre de masse au milieu du sprite
- **Animation idle** : Respiration subtile (2-3 pixels de mouvement)
- **Direction** : 8 directions minimum (ou rotation smooth Godot)
- **Lueur d'arme** : Feedback quand prêt à tirer

### 👹 SPRITES ENNEMIS

**Hiérarchie visuelle** :
1. **Ennemis communs** : Formes simples, 1 couleur dominante, 3-4 couleurs total
2. **Ennemis elites** : Détails supplémentaires, aura/effet, 5-6 couleurs
3. **Boss** : Grandes silhouettes, animations complexes, gimmick visuel unique

**Règles** :
- Yeux rouges/clignotants pour hostilité
- Palette distincte par type d'ennemi
- Taille proportionnelle à la menace
- Sang/destruction visible sur dégâts

### 💥 PROJECTILES

**Principes** :
- **Vitesse = longueur** : Projectiles rapides = traits longs
- **Couleur = type de dégât** :
  - Rouge/Orange = Feu/explosif
  - Bleu = Glace/magie
  - Vert = Poison
  - Jaune/Blanc = Énergie pure
- **Queue de comète** : Feedback de direction
- **Hitbox visible** : Contour subtil pour lisibilité

**Spécifications** :
- Taille : 8x8 à 16x16 selon puissance
- Rotation : Vers direction de tir
- Glow/Bloom léger pour magie

### 🗺️ TILESETS

**Structure** :
```
Base Layer :    Sol (16x16 tiles)
Detail Layer :  Herbes, gravats, débris (16x16 ou 32x32)
Wall Layer :    Murs verticaux (16x32 ou 32x32)
Overlay :       Ombres, lumières (transparents)
```

**Règles de tile** :
- **Autotile compatible** : 16 tiles minimum pour sols naturels
- **Transitions nettes** : Sol → Mur sans pixels flottants
- **Pattern répétable** : Pas de jointure visible
- **Tuiles de cassure** : 3-4 variantes par type pour diversité

**Exemples de tiles requis** :
- Sol herbe (4 variantes)
- Sol terre (4 variantes)
- Sol pierre (4 variantes)
- Murs verticaux (coins, fins, milieu)
- Décorations (cailloux, herbes hautes, racines)

---

## 5. UI / HUD / LISIBILITÉ

### 🎨 STYLE UI GLOBAL

**Principes** :
- **Minimaliste** : Pas d'intrusion visuelle sur le gameplay
- **Lisible** : Taille de police suffisante, contrastes forts
- **Immédiat** : Information visible en 1/10ème de seconde

**Palette UI** :
- Fond HUD : #1a1c2c à 80% alpha
- Bordures : #b8a66b (or ancien)
- Texte principal : #d4c5b9 (blanc cassé)
- Texte secondaire : #7da3c9 (bleu gris)
- Alertes : #c23d55 (rouge vif)
- Succès : #5c8a3d (vert)

### 📊 HUD GAMEPLAY

**Barre de vie** :
- Position : Haut-gauche, 200x20px
- Fond : #2a2a2a avec bordure #b8a66b 2px
- Remplissage : Dégradé #8b2635 → #c23d55
- Segments : Divisions visibles pour estimation rapide

**XP / Level** :
- Position : Sous barre de vie
- Format compact : "LVL 5 | XP: 450/500"
- Barre fine 150x8px sous le texte

**Armes actives** :
- Position : Bas-centre ou bas-droite
- Format : 4 icônes 24x24px avec niveau
- Cooldown visuel : Overlay gris semi-transparent
- Sélectionnée : Bordure dorée pulsante

**Buffs** :
- Position : À côté des armes ou en haut-droite
- Format : 4 icônes 20x20px empilées
- Timer : Anneau dégressif autour de l'icône

### ⚡ FEEDBACK VISUEL

**Dégâts infligés** :
- Nombres flottants : Blanc avec outline noir
- Direction : Monte puis disperse
- Critique : Plus grand, couleur or, effet de shake

**Dégâts reçus** :
- Screen flash : Rouge transparent 20% pendant 0.1s
- Knockback visuel : Sprite blanc pendant 0.05s
- Sang : Particules rouges 4x4px

**XP collecté** :
- Orbes : Diamants cyan 8x8px
- Animation : Aspiration vers joueur
- Flash : Halo blanc autour du joueur

**Level Up** :
- Pause immédiate
- Overlay sombre 85%
- Cartes de choix : 300x400px centrées
- Glow doré sur sélection

---

## 6. ANIMATIONS & FX

### 🎬 PRINCIPES D'ANIMATION

**Frame rate** : 12 FPS pour personnages, 24 FPS pour FX rapides

**Walk cycle** : 4 frames minimum
1. Contact
2. Pose passée
3. Hauteur max
4. Pose passée inverse

**Attaque** :
- Anticipation : 2 frames (retrait)
- Action : 1-2 frames (impact)
- Recovery : 2 frames (retour)

**Mort/Destruction** :
- Flash blanc 1 frame
- Décomposition en particules
- Tache de sang persistante (optionnel)

### ✨ PARTICULES & EFFETS

**Explosion** :
- Core : Cercle orange 16x16 → 32x32
- Smoke : Gris dégressif, 8 frames
- Sparks : Pixels jaunes directionnels

**Impact projectile** :
- Flash : 4x4px blanc
- Débris : 2-3 pixels directionnels
- Decal : Tache temporaire au sol

**Aura/Magie** :
- Pulsation : Scale 0.9 → 1.1
- Particules : Émanation régulière
- Couleur : Selon type (voir Projectiles)

---

## 7. WORKFLOW DE PRODUCTION

### 📁 ORGANISATION DES FICHIERS

```
Assets/
├── Characters/
│   ├── Player/           (idle, walk, attack, death)
│   └── Enemies/
│       ├── Common/       (3-5 types)
│       ├── Elite/        (2-3 types)
│       └── Bosses/       (1 par biome)
├── Projectiles/
│   ├── Bullets/          (par type d'arme)
│   └── Effects/          (explosions, impacts)
├── Environment/
│   ├── Tilesets/         (par biome)
│   │   ├── Village/
│   │   ├── Cemetery/
│   │   ├── Desert/
│   │   └── Urban/
│   └── Props/            (décorations interactives)
├── UI/
│   ├── HUD/
│   ├── Icons/            (armes, buffs, ressources)
│   ├── Menus/            (backgrounds, boutons)
│   └── Fonts/            (pixel fonts TTF/OTF)
└── FX/
    ├── Particles/
    └── Animations/       (animations génériques)
```

### 🛠️ OUTILS RECOMMANDÉS

**Logiciels** :
- **Aseprite** (principal) — animation pixel art
- **Photoshop/GIMP** — tilesets complexes
- **ShoeBox** — spritesheets/atlases
- **Tiled** — test de tilesets

**Plugins Godot** :
- Aseprite Wizard (import direct .ase)
- TileMap layered

### ✅ CHECKLIST DE VALIDATION

Pour chaque asset :
- [ ] Lisible sur fond sombre
- [ ] Lisible sur fond clair (test inversé)
- [ ] Animations fluides (pas de sauts visuels)
- [ ] Couleurs dans la palette définie
- [ ] Taille conforme aux specs
- [ ] Pivot correctement placé
- [ ] Pas de pixels flottants isolés
- [ ] Contraste suffisant avec environnement
- [ ] Reconnaissance en 0.1s (test silhouette)

---

## 8. RÉSUMÉ EXÉCUTIF

### Ce qu'il faut retenir

1. **16-bit cohérent** — Pas de mélange de résolutions
2. **Dark fantasy** — Sombre mais lisible, jamais gris-boue
3. **Silhouettes fortes** — Reconnaissance immédiate
4. **Palette maîtrisée** — 16 couleurs base, 4-5 par sprite
5. **Lisibilité avant tout** — Hotline Miami comme référence de clarté
6. **Feedback visuel fort** — Chaque action a un effet visible

### Premiers assets à produire (priorité)

1. Player sprite (idle + walk 4 directions)
2. 3 ennemis de base (silhouettes distinctes)
3. Tileset Village (16 tiles minimum)
4. UI HUD (barres de vie/XP)
5. 2-3 types de projectiles
6. FX essentiels (explosion, impact, collecte XP)

---

*Direction artistique v1.0 — Prêt pour production*
