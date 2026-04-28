using Godot;

namespace TopDownShooter.Player;

public partial class CameraShake : Node
{
    private Camera2D _camera;
    private float _shakeIntensity;
    private float _shakeDuration;
    private float _shakeTimer;
    
    public override void _Ready()
    {
        _camera = GetParent() as Camera2D;
    }
    
    public override void _Process(double delta)
    {
        if (_shakeTimer > 0 && _camera != null)
        {
            _shakeTimer -= (float)delta;
            float shakeAmount = _shakeIntensity * (_shakeTimer / _shakeDuration);
            
            _camera.Offset = new Vector2(
                (float)GD.RandRange(-shakeAmount, shakeAmount),
                (float)GD.RandRange(-shakeAmount, shakeAmount)
            );
            
            if (_shakeTimer <= 0)
            {
                _camera.Offset = Vector2.Zero;
            }
        }
    }
    
    public void Shake(float duration, float intensity)
    {
        _shakeDuration = duration;
        _shakeTimer = duration;
        _shakeIntensity = intensity;
    }
}
