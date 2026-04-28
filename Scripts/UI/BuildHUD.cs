using Godot;
using System.Collections.Generic;
using TopDownShooter.Weapons;
using TopDownShooter.Buffs;

namespace TopDownShooter.UI;

public partial class BuildHUD : Control
{
    private const int MaxSlots = 4;
    
    // Weapon slots (top left, below main HUD)
    private ColorRect[] _weaponSlots = new ColorRect[MaxSlots];
    private Label[] _weaponLabels = new Label[MaxSlots];
    private Label[] _weaponLevelLabels = new Label[MaxSlots];
    private Node2D[] _weaponIcons = new Node2D[MaxSlots];
    
    // Buff slots (top right)
    private ColorRect[] _buffSlots = new ColorRect[MaxSlots];
    private Label[] _buffLabels = new Label[MaxSlots];
    private Label[] _buffLevelLabels = new Label[MaxSlots];
    private Node2D[] _buffIcons = new Node2D[MaxSlots];
    
    // Colors
    private readonly Color _weaponColor = new Color(0.2f, 0.5f, 0.9f, 0.9f);
    private readonly Color _weaponEmptyColor = new Color(0.1f, 0.2f, 0.4f, 0.5f);
    private readonly Color _buffColor = new Color(0.7f, 0.3f, 0.8f, 0.9f);
    private readonly Color _buffEmptyColor = new Color(0.3f, 0.15f, 0.4f, 0.5f);
    private readonly Color _textColor = new Color(1f, 1f, 1f);
    
    // Icon prefabs
    private PackedScene _weaponIconsScene;
    private PackedScene _buffIconsScene;
    
    public override void _Ready()
    {
        // Load icon scenes
        _weaponIconsScene = GD.Load<PackedScene>("res://PlaceholderAssets/UI/WeaponIcons.tscn");
        _buffIconsScene = GD.Load<PackedScene>("res://PlaceholderAssets/UI/BuffIcons.tscn");
        
        CreateWeaponHUD();
        CreateBuffHUD();
        UpdateDisplay();
    }
    
    private void CreateWeaponHUD()
    {
        // Title
        var weaponTitle = new Label
        {
            Text = "WEAPONS",
            Position = new Vector2(20, 160),
            Size = new Vector2(200, 20)
        };
        weaponTitle.AddThemeFontSizeOverride("font_size", 14);
        weaponTitle.AddThemeColorOverride("font_color", _weaponColor);
        AddChild(weaponTitle);
        
        // Create 4 weapon slots
        for (int i = 0; i < MaxSlots; i++)
        {
            var slot = new ColorRect
            {
                Position = new Vector2(20 + i * 55, 185),
                Size = new Vector2(50, 50),
                Color = _weaponEmptyColor
            };
            AddChild(slot);
            _weaponSlots[i] = slot;
            
            // Weapon name (abbreviated)
            var nameLabel = new Label
            {
                Position = new Vector2(20 + i * 55, 195),
                Size = new Vector2(50, 15),
                HorizontalAlignment = HorizontalAlignment.Center,
                Text = ""
            };
            nameLabel.AddThemeFontSizeOverride("font_size", 10);
            nameLabel.AddThemeColorOverride("font_color", _textColor);
            AddChild(nameLabel);
            _weaponLabels[i] = nameLabel;
            
            // Level label
            var levelLabel = new Label
            {
                Position = new Vector2(20 + i * 55, 215),
                Size = new Vector2(50, 15),
                HorizontalAlignment = HorizontalAlignment.Center,
                Text = ""
            };
            levelLabel.AddThemeFontSizeOverride("font_size", 10);
            levelLabel.AddThemeColorOverride("font_color", new Color(1f, 0.9f, 0.2f));
            AddChild(levelLabel);
            _weaponLevelLabels[i] = levelLabel;
            
            // Icon container
            _weaponIcons[i] = null;
        }
    }
    
    private void CreateBuffHUD()
    {
        // Title (top right)
        var buffTitle = new Label
        {
            Text = "BUFFS",
            Position = new Vector2(1700, 160),
            Size = new Vector2(200, 20),
            HorizontalAlignment = HorizontalAlignment.Right
        };
        buffTitle.AddThemeFontSizeOverride("font_size", 14);
        buffTitle.AddThemeColorOverride("font_color", _buffColor);
        AddChild(buffTitle);
        
        // Create 4 buff slots
        for (int i = 0; i < MaxSlots; i++)
        {
            var slot = new ColorRect
            {
                Position = new Vector2(1850 - i * 55, 185),
                Size = new Vector2(50, 50),
                Color = _buffEmptyColor
            };
            AddChild(slot);
            _buffSlots[i] = slot;
            
            // Buff name (abbreviated)
            var nameLabel = new Label
            {
                Position = new Vector2(1850 - i * 55, 195),
                Size = new Vector2(50, 15),
                HorizontalAlignment = HorizontalAlignment.Center,
                Text = ""
            };
            nameLabel.AddThemeFontSizeOverride("font_size", 10);
            nameLabel.AddThemeColorOverride("font_color", _textColor);
            AddChild(nameLabel);
            _buffLabels[i] = nameLabel;
            
            // Level label
            var levelLabel = new Label
            {
                Position = new Vector2(1850 - i * 55, 215),
                Size = new Vector2(50, 15),
                HorizontalAlignment = HorizontalAlignment.Center,
                Text = ""
            };
            levelLabel.AddThemeFontSizeOverride("font_size", 10);
            levelLabel.AddThemeColorOverride("font_color", new Color(1f, 0.9f, 0.2f));
            AddChild(levelLabel);
            _buffLevelLabels[i] = levelLabel;
            
            // Icon container
            _buffIcons[i] = null;
        }
    }
    
    public override void _Process(double delta)
    {
        // Update display every frame to catch changes
        UpdateDisplay();
    }
    
    private void UpdateDisplay()
    {
        var player = GetTree()?.GetFirstNodeInGroup("Player");
        if (player == null) return;
        
        // Get managers
        var weaponManager = player.GetNodeOrNull<WeaponManager>("WeaponManager");
        var buffManager = player.GetNodeOrNull<BuffManager>("BuffManager");
        
        // Update weapon slots
        var weapons = weaponManager?.EquippedWeapons;
        if (weapons != null)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                if (i < weapons.Count)
                {
                    var weapon = weapons[i];
                    _weaponSlots[i].Color = _weaponColor;
                    _weaponLabels[i].Text = GetShortName(weapon.Name);
                    _weaponLevelLabels[i].Text = $"Lv{weapon.Level}";
                    
                    // Update icon
                    UpdateWeaponIcon(i, weapon.Name);
                }
                else
                {
                    _weaponSlots[i].Color = _weaponEmptyColor;
                    _weaponLabels[i].Text = "";
                    _weaponLevelLabels[i].Text = "";
                    
                    // Remove icon
                    if (_weaponIcons[i] != null)
                    {
                        _weaponIcons[i].QueueFree();
                        _weaponIcons[i] = null;
                    }
                }
            }
        }
        
        // Update buff slots
        var buffs = buffManager?.ActiveBuffs;
        if (buffs != null)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                if (i < buffs.Count)
                {
                    var buff = buffs[i];
                    _buffSlots[i].Color = _buffColor;
                    _buffLabels[i].Text = GetShortName(buff.Name);
                    _buffLevelLabels[i].Text = $"Lv{buff.Level}";
                    
                    // Update icon
                    UpdateBuffIcon(i, buff.Name);
                }
                else
                {
                    _buffSlots[i].Color = _buffEmptyColor;
                    _buffLabels[i].Text = "";
                    _buffLevelLabels[i].Text = "";
                    
                    // Remove icon
                    if (_buffIcons[i] != null)
                    {
                        _buffIcons[i].QueueFree();
                        _buffIcons[i] = null;
                    }
                }
            }
        }
    }
    
    private void UpdateWeaponIcon(int slot, string weaponName)
    {
        // Remove old icon
        if (_weaponIcons[slot] != null)
        {
            _weaponIcons[slot].QueueFree();
        }
        
        if (_weaponIconsScene == null) return;
        
        // Instantiate icons scene
        var iconsRoot = _weaponIconsScene.Instantiate<Node2D>();
        
        // Get specific icon
        string iconNodeName = weaponName switch
        {
            "Basic Shot" => "WeaponProjectile",
            "Rapid Fire" => "WeaponRapid",
            "Shotgun" => "WeaponShotgun",
            "Piercing Shot" or "Laser Beam" => "WeaponLaser",
            _ => "WeaponProjectile"
        };
        
        var targetIcon = iconsRoot.GetNodeOrNull<Node2D>(iconNodeName);
        if (targetIcon != null)
        {
            // Remove from temp root and add to HUD
            targetIcon.GetParent().RemoveChild(targetIcon);
            targetIcon.Owner = null; // Fix ownership warning
            AddChild(targetIcon);
            
            // Position centered in slot
            targetIcon.Position = new Vector2(20 + slot * 55 + 25, 185 + 25);
            targetIcon.Scale = new Vector2(1.5f, 1.5f);
            
            _weaponIcons[slot] = targetIcon;
        }
        
        // Cleanup unused icons
        iconsRoot.QueueFree();
    }
    
    private void UpdateBuffIcon(int slot, string buffName)
    {
        // Remove old icon
        if (_buffIcons[slot] != null)
        {
            _buffIcons[slot].QueueFree();
        }
        
        if (_buffIconsScene == null) return;
        
        // Instantiate icons scene
        var iconsRoot = _buffIconsScene.Instantiate<Node2D>();
        
        // Get specific icon
        string iconNodeName = buffName switch
        {
            "Speed Up" => "BuffSpeed",
            "Damage Up" => "BuffDamage",
            "Armor" or "Resistance" => "BuffArmor",
            "Multishot" or "Fire Rate Up" => "BuffMulti",
            _ => "BuffSpeed"
        };
        
        var targetIcon = iconsRoot.GetNodeOrNull<Node2D>(iconNodeName);
        if (targetIcon != null)
        {
            // Remove from temp root and add to HUD
            targetIcon.GetParent().RemoveChild(targetIcon);
            targetIcon.Owner = null; // Fix ownership warning
            AddChild(targetIcon);
            
            // Position centered in slot
            targetIcon.Position = new Vector2(1850 - slot * 55 + 25, 185 + 25);
            targetIcon.Scale = new Vector2(1.5f, 1.5f);
            
            _buffIcons[slot] = targetIcon;
        }
        
        // Cleanup unused icons
        iconsRoot.QueueFree();
    }
    
    private string GetShortName(string fullName)
    {
        // Return abbreviated name for display
        return fullName switch
        {
            "Basic Shot" => "BASIC",
            "Double Shot" => "DBL",
            "Shotgun" => "SHOT",
            "Rapid Fire" => "FAST",
            "Piercing Shot" => "PIERCE",
            "Orbiting Orbs" => "ORBS",
            "Explosion" => "BOOM",
            "Burst Fire" => "BURST",
            "Laser Beam" => "LASER",
            "Heavy Projectile" => "HEAVY",
            "Damage Up" => "DMG",
            "Fire Rate Up" => "RATE",
            "Speed Up" => "SPD",
            "Projectile Size Up" => "SIZE",
            "Attack Range Up" => "RNG",
            "Projectile Speed Up" => "VEL",
            "XP Magnet" => "XP",
            "Multishot" => "MULTI",
            "Armor" => "ARMOR",
            "Critical Chance" => "CRIT",
            _ => fullName.Length > 4 ? fullName[..4].ToUpper() : fullName.ToUpper()
        };
    }
}
