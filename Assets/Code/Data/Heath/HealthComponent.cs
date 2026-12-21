using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    [SerializeField] private float currentHealth;
    [SerializeField] private float maxHealth;

    public void Heal(float amount)
    {
        currentHealth += amount;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
    }

    private void OnValidate()
    {
        currentHealth = maxHealth;
    }
}