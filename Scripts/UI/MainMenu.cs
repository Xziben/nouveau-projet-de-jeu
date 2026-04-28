using Godot;

namespace TopDownShooter.UI;

public partial class MainMenu : Control
{
	[Export] public string GameScenePath { get; set; } = "res://Scenes/MainRogue.tscn";
	
	public override void _Ready()
	{
		CreateUI();
	}
	
	private void CreateUI()
	{
		// Background color
		var bg = new ColorRect
		{
			Name = "Background",
			Size = new Vector2(1920, 1080),
			Color = new Color(0.08f, 0.08f, 0.12f, 1f)
		};
		AddChild(bg);
		
		// Title
		var title = new Label
		{
			Name = "Title",
			Text = "ROGUE SHOOTER",
			Position = new Vector2(0, 200),
			Size = new Vector2(1920, 100),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		title.AddThemeFontSizeOverride("font_size", 72);
		title.AddThemeColorOverride("font_color", new Color(0.2f, 0.8f, 1f));
		AddChild(title);
		
		// Subtitle
		var subtitle = new Label
		{
			Name = "Subtitle",
			Text = "Top-Down Roguelike Action",
			Position = new Vector2(0, 320),
			Size = new Vector2(1920, 40),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		subtitle.AddThemeFontSizeOverride("font_size", 24);
		subtitle.AddThemeColorOverride("font_color", new Color(0.6f, 0.6f, 0.7f));
		AddChild(subtitle);
		
		// Start Game button
		var startButton = new Button
		{
			Name = "StartButton",
			Text = "START GAME",
			Position = new Vector2(860, 450),
			Size = new Vector2(200, 60)
		};
		startButton.AddThemeFontSizeOverride("font_size", 28);
		startButton.Pressed += OnStartPressed;
		AddChild(startButton);
		
		// Quit button
		var quitButton = new Button
		{
			Name = "QuitButton",
			Text = "QUIT",
			Position = new Vector2(860, 540),
			Size = new Vector2(200, 50)
		};
		quitButton.AddThemeFontSizeOverride("font_size", 24);
		quitButton.Pressed += OnQuitPressed;
		AddChild(quitButton);
		
		// Instructions
		var instructions = new Label
		{
			Name = "Instructions",
			Text = "WASD to Move | Mouse to Aim & Shoot",
			Position = new Vector2(0, 700),
			Size = new Vector2(1920, 30),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		instructions.AddThemeFontSizeOverride("font_size", 18);
		instructions.AddThemeColorOverride("font_color", new Color(0.5f, 0.5f, 0.5f));
		AddChild(instructions);
		
		// Focus start button
		startButton.GrabFocus();
	}
	
	private void OnStartPressed()
	{
		GD.Print("Loading game scene...");
		GetTree().ChangeSceneToFile(GameScenePath);
	}
	
	private void OnQuitPressed()
	{
		GetTree().Quit();
	}
	
	public override void _Process(double delta)
	{
		// Keyboard shortcuts
		if (Input.IsActionJustPressed("ui_accept") || Input.IsKeyPressed(Key.Enter))
		{
			OnStartPressed();
		}
		if (Input.IsKeyPressed(Key.Escape))
		{
			OnQuitPressed();
		}
	}
}
