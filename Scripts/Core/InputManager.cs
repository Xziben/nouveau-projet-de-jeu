using Godot;

namespace TopDownShooter.Core;

public partial class InputManager : Node
{
    public static InputManager Instance { get; private set; }
    
    public Vector2 MoveInput { get; private set; }
    public bool IsShooting { get; private set; }
    public bool IsRestartPressed { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
    }

    public override void _Process(double delta)
    {
        MoveInput = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        IsShooting = Input.IsActionPressed("shoot");
        IsRestartPressed = Input.IsActionJustPressed("restart");
    }
}
