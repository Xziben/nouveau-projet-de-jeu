using Godot;
using System;

namespace TopDownShooter.Combat;

[GlobalClass]
public partial class Health : Node
{
    [Export] public int MaxHealth { get; set; } = 2;
    
    public int CurrentHealth { get; private set; }
    
    public event Action OnDeath;
    public event Action<int> OnHealthChanged;
    
    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
    }
    
    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        
        CurrentHealth -= amount;
        OnHealthChanged?.Invoke(CurrentHealth);
        
        if (CurrentHealth <= 0)
        {
            Die();
        }
    }
    
    public void Reset()
    {
        CurrentHealth = MaxHealth;
    }
    
    private void Die()
    {
        OnDeath?.Invoke();
    }
}
