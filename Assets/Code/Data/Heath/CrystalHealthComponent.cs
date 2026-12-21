using System;
using UnityConsole;

[ConsoleContainer("crystal_health")]
public class CrystalHealthComponent : HealthComponent
{
    public event Action<float> OnCrystalDamaged;
    public event Action OnCrystalDestroyed;

    [ConsoleCommand("take_damage")]
    public override void TakeDamage(float amount)
    {
        base.TakeDamage(amount);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnCrystalDestroyed?.Invoke();
            return;
        }

        OnCrystalDamaged?.Invoke(amount);
    }
}