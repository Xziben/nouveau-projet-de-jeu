using Godot;

namespace TopDownShooter.UI;

public partial class GameOverUI : Control
{
    public override void _Ready()
    {
        Visible = false;
        ProcessMode = ProcessModeEnum.Always;
        
        // Create UI elements if they don't exist
        if (GetChildCount() == 0)
        {
            CreateUI();
        }
    }
    
    private void CreateUI()
    {
        // Semi-transparent background
        var bg = new ColorRect
        {
            Name = "Background",
            Size = new Vector2(1920, 1080),
            Color = new Color(0, 0, 0, 0.8f)
        };
        AddChild(bg);
        
        // Game Over title
        var title = new Label
        {
            Name = "Title",
            Text = "GAME OVER",
            Position = new Vector2(0, 300),
            Size = new Vector2(1920, 100),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeFontSizeOverride("font_size", 72);
        title.AddThemeColorOverride("font_color", new Color(1f, 0.2f, 0.2f));
        AddChild(title);
        
        // Restart button
        var button = new Button
        {
            Name = "RestartButton",
            Text = "RESTART",
            Position = new Vector2(860, 500),
            Size = new Vector2(200, 60)
        };
        button.AddThemeFontSizeOverride("font_size", 28);
        button.Pressed += OnRestartPressed;
        AddChild(button);
        
        // Instructions
        var instructions = new Label
        {
            Name = "Instructions",
            Text = "Press R to restart",
            Position = new Vector2(0, 600),
            Size = new Vector2(1920, 30),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        instructions.AddThemeFontSizeOverride("font_size", 20);
        AddChild(instructions);
    }
    
    public void ShowGameOver()
    {
        Visible = true;
        GetTree().Paused = true;
        
        // Find button and grab focus
        var button = GetNodeOrNull<Button>("RestartButton");
        button?.GrabFocus();
    }
    
    private void OnRestartPressed()
    {
        // Unpause first
        GetTree().Paused = false;
        
        // Hide this UI before reloading
        Visible = false;
        
        // Use deferred call to ensure proper cleanup
        CallDeferred(nameof(DeferredReload));
    }
    
    private void DeferredReload()
    {
        // Reload the current scene
        var result = GetTree().ReloadCurrentScene();
        if (result != Error.Ok)
        {
            GD.PushError($"Failed to reload scene: {result}");
        }
    }
    
    public override void _Process(double delta)
    {
        if (Visible && Input.IsActionJustPressed("restart"))
        {
            OnRestartPressed();
        }
    }
}
