using Godot;

namespace TopDownShooter.Combat;

public static class DamageSystem
{
    public static void ApplyDamage(Node target, int damage)
    {
        if (target == null || damage <= 0) return;
        
        var health = target.GetNodeOrNull<Health>("Health");
        
        if (health == null)
        {
            foreach (var child in target.GetChildren())
            {
                if (child is Health h)
                {
                    health = h;
                    break;
                }
            }
        }
        
        health?.TakeDamage(damage);
    }
}
