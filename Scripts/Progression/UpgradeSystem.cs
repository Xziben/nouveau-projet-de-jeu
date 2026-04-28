using Godot;
using System.Collections.Generic;
using System.Linq;
using TopDownShooter.Weapons;
using TopDownShooter.Buffs;

namespace TopDownShooter.Progression;

public enum ChoiceType
{
    Weapon,
    Buff
}

public class UpgradeChoice
{
    public ChoiceType Type { get; set; }
    public WeaponType? WeaponType { get; set; }
    public BuffType? BuffType { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int CurrentLevel { get; set; }
    public bool IsNew { get; set; }
    public bool IsMaxLevel { get; set; }
}

public partial class UpgradeSystem : Node
{
    [Export] public int ChoicesPerLevelUp { get; set; } = 3;
    
    private bool _isSelectingUpgrade;
    private Weapons.WeaponManager _weaponManager;
    private Buffs.BuffManager _buffManager;
    private List<UpgradeChoice> _pendingChoices;
    
    public override void _Ready()
    {
        // Don't try to find player here - scene may not be fully loaded
        ProcessMode = ProcessModeEnum.Always;
    }
    
    public void ShowUpgradeSelection()
    {
        if (_isSelectingUpgrade) return;
        
        // Always get fresh references to managers
        var player = GetTree().GetFirstNodeInGroup("Player");
        if (player != null)
        {
            _weaponManager = player.GetNodeOrNull<Weapons.WeaponManager>("WeaponManager");
            _buffManager = player.GetNodeOrNull<Buffs.BuffManager>("BuffManager");
        }
        
        if (_weaponManager == null || _buffManager == null)
        {
            GD.PushError("WeaponManager or BuffManager not found! Player may not be ready.");
            return;
        }
        
        _isSelectingUpgrade = true;
        GetTree().Paused = true;
        
        _pendingChoices = GenerateChoices(ChoicesPerLevelUp);
        CallDeferred(nameof(CreateUpgradeUIInternal));
    }
    
    private List<UpgradeChoice> GenerateChoices(int count)
    {
        var choices = new List<UpgradeChoice>();
        var random = new System.Random();
        
        // Get available weapons (not BasicShot which is default)
        var availableWeapons = WeaponDatabase.GetAllWeapons()
            .Where(w => _weaponManager.GetWeaponLevel(w.Type) < w.MaxLevel)
            .ToList();
        
        // Get available buffs
        var availableBuffs = BuffDatabase.GetAllBuffs()
            .Where(b => _buffManager.GetBuffLevel(b.Type) < b.MaxLevel)
            .ToList();
        
        // Mix weapons and buffs
        var allOptions = new List<UpgradeChoice>();
        
        foreach (var weapon in availableWeapons)
        {
            int level = _weaponManager.GetWeaponLevel(weapon.Type);
            allOptions.Add(new UpgradeChoice
            {
                Type = ChoiceType.Weapon,
                WeaponType = weapon.Type,
                Name = weapon.Name,
                Description = weapon.Description,
                CurrentLevel = level,
                IsNew = level == 0,
                IsMaxLevel = level >= weapon.MaxLevel
            });
        }
        
        foreach (var buff in availableBuffs)
        {
            int level = _buffManager.GetBuffLevel(buff.Type);
            allOptions.Add(new UpgradeChoice
            {
                Type = ChoiceType.Buff,
                BuffType = buff.Type,
                Name = buff.Name,
                Description = buff.Description,
                CurrentLevel = level,
                IsNew = level == 0,
                IsMaxLevel = level >= buff.MaxLevel
            });
        }
        
        // Pick random choices without duplicates
        while (choices.Count < count && allOptions.Count > 0)
        {
            int index = random.Next(allOptions.Count);
            choices.Add(allOptions[index]);
            allOptions.RemoveAt(index);
        }
        
        return choices;
    }
    
    private void CreateUpgradeUIInternal()
    {
        if (_pendingChoices == null) return;
        
        var choices = _pendingChoices;
        var canvas = new CanvasLayer 
        { 
            Name = "UpgradeMenu",
            ProcessMode = ProcessModeEnum.Always,
            Layer = 100 // Ensure it's on top
        };
        AddChild(canvas);
        
        GD.Print($"Creating upgrade UI with {choices.Count} choices");
        
        // Background
        var bg = new ColorRect
        {
            Size = new Vector2(1920, 1080),
            Color = new Color(0, 0, 0, 0.85f)
        };
        canvas.AddChild(bg);
        
        // Title
        var title = new Label
        {
            Text = "LEVEL UP! Choose your upgrade:",
            Position = new Vector2(0, 80),
            Size = new Vector2(1920, 50),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeFontSizeOverride("font_size", 40);
        canvas.AddChild(title);
        
        // Slots info
        var slotsInfo = new Label
        {
            Position = new Vector2(0, 140),
            Size = new Vector2(1920, 30),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        int weaponSlotsUsed = _weaponManager.EquippedWeapons.Count;
        int buffSlotsUsed = _buffManager.ActiveBuffs.Count;
        slotsInfo.Text = $"Weapons: {weaponSlotsUsed}/{Weapons.WeaponManager.MaxWeaponSlots}  |  Buffs: {buffSlotsUsed}/{Buffs.BuffManager.MaxBuffSlots}";
        slotsInfo.AddThemeFontSizeOverride("font_size", 20);
        canvas.AddChild(slotsInfo);
        
        // Buttons for choices - centered
        float cardWidth = 300;
        float cardSpacing = 40;
        float totalWidth = choices.Count * cardWidth + (choices.Count - 1) * cardSpacing;
        float startX = (1920 - totalWidth) / 2 + cardWidth / 2;
        
        for (int i = 0; i < choices.Count; i++)
        {
            var choice = choices[i];
            float xPos = startX + i * (cardWidth + cardSpacing);
            CreateChoiceButton(canvas, choice, i, xPos);
        }
    }
    
    private void CreateChoiceButton(CanvasLayer canvas, UpgradeChoice choice, int index, float xPos)
    {
        // Card background
        var card = new ColorRect
        {
            Position = new Vector2(xPos - 150, 250),
            Size = new Vector2(300, 400),
            Color = choice.Type == ChoiceType.Weapon ? new Color(0.2f, 0.3f, 0.5f, 0.9f) : new Color(0.3f, 0.2f, 0.5f, 0.9f)
        };
        canvas.AddChild(card);
        
        // Type label
        var typeLabel = new Label
        {
            Text = choice.Type == ChoiceType.Weapon ? "[WEAPON]" : "[BUFF]",
            Position = new Vector2(xPos - 140, 270),
            Size = new Vector2(280, 30),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        typeLabel.AddThemeFontSizeOverride("font_size", 16);
        canvas.AddChild(typeLabel);
        
        // Name
        var nameLabel = new Label
        {
            Text = choice.Name,
            Position = new Vector2(xPos - 140, 310),
            Size = new Vector2(280, 40),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        nameLabel.AddThemeFontSizeOverride("font_size", 24);
        canvas.AddChild(nameLabel);
        
        // Level indicator - show current level and what you'll get
        string levelText;
        if (choice.IsNew)
            levelText = "NEW! → Level 1";
        else
            levelText = $"Level {choice.CurrentLevel} → {choice.CurrentLevel + 1}";
            
        var levelLabel = new Label
        {
            Text = levelText,
            Position = new Vector2(xPos - 140, 360),
            Size = new Vector2(280, 30),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        levelLabel.AddThemeFontSizeOverride("font_size", 20);
        if (choice.IsNew)
            levelLabel.AddThemeColorOverride("font_color", new Color(1f, 0.9f, 0.3f));
        else
            levelLabel.AddThemeColorOverride("font_color", new Color(0.3f, 1f, 0.5f));
        canvas.AddChild(levelLabel);
        
        // Description
        var descLabel = new Label
        {
            Text = choice.Description,
            Position = new Vector2(xPos - 140, 410),
            Size = new Vector2(280, 100),
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.Word
        };
        descLabel.AddThemeFontSizeOverride("font_size", 16);
        canvas.AddChild(descLabel);
        
        // Button - must use Always process mode to work when paused
        var button = new Button
        {
            Text = "SELECT",
            Position = new Vector2(xPos - 120, 530),
            Size = new Vector2(240, 60),
            ProcessMode = ProcessModeEnum.Always,
            MouseFilter = Control.MouseFilterEnum.Stop // Ensure mouse events are captured
        };
        button.AddThemeFontSizeOverride("font_size", 24);
        
        // Capture choice in local variable to avoid closure issues
        var capturedChoice = choice;
        button.Pressed += () => OnSelectButtonPressed(capturedChoice, canvas);
        canvas.AddChild(button);
        
        GD.Print($"Button created for {choice.Name}");
        
        // Auto-focus first button
        if (index == 0)
        {
            button.GrabFocus();
        }
    }
    
    private void OnSelectButtonPressed(UpgradeChoice choice, CanvasLayer ui)
    {
        GD.Print($"Selected: {choice.Name} ({choice.Type})");
        SelectChoice(choice, ui);
    }
    
    private void SelectChoice(UpgradeChoice choice, CanvasLayer ui)
    {
        bool success = false;
        
        if (choice.Type == ChoiceType.Weapon && choice.WeaponType != null)
        {
            var weaponType = choice.WeaponType.Value;
            success = _weaponManager.TryAddWeapon(weaponType);
            if (success)
            {
                GD.Print($"Weapon upgraded: {choice.Name} is now level {_weaponManager.GetWeaponLevel(weaponType)}");
            }
        }
        else if (choice.Type == ChoiceType.Buff && choice.BuffType != null)
        {
            var buffType = choice.BuffType.Value;
            success = _buffManager.TryAddBuff(buffType);
            if (success)
            {
                GD.Print($"Buff upgraded: {choice.Name} is now level {_buffManager.GetBuffLevel(buffType)}");
            }
        }
        
        if (!success)
        {
            GD.Print("Failed to add upgrade - slots full or max level reached!");
        }
        
        // Cleanup UI and unpause
        _isSelectingUpgrade = false;
        GetTree().Paused = false;
        
        // Remove UI after unpausing to avoid input issues
        if (IsInstanceValid(ui))
        {
            ui.QueueFree();
        }
    }
    
    public bool IsSelectingUpgrade => _isSelectingUpgrade;
}
