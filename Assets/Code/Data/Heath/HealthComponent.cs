using System.Collections;
using UnityEngine;

public abstract class HealthComponent : MonoBehaviour
{
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    public bool Invulnerable { get; set; }

    [Header("Health")]
    [SerializeField] protected float currentHealth;
    [SerializeField] protected float maxHealth = 100f;

    [Header("Damage Flash")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Material flashMaterial; // uses Custom/SpriteFlash
    [SerializeField] private float duration = 0.15f;

    private Material originalMaterial;
    private Material flashInstance;
    private Coroutine routine;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        originalMaterial = spriteRenderer.sharedMaterial;
        flashInstance = new Material(flashMaterial);
        flashInstance.SetFloat("_FlashAmount", 1f);
    }

    protected virtual void OnDestroy()
    {
        if (flashInstance != null) Destroy(flashInstance);
    }

    public void Flash()
    {
        if (!isActiveAndEnabled) return;

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine());
    }

    public virtual void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    public virtual void TakeDamage(float amount)
    {
        if (Invulnerable) return;

        Flash();
        HitStop.Instance.Stop(0.05f);
        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        DamageNumberSystem.Instance.Show(transform.position + Vector3.up * 0.5f, amount);
    }

    private void OnValidate()
    {
        currentHealth = maxHealth;
    }

    private IEnumerator FlashRoutine()
    {
        spriteRenderer.sharedMaterial = flashInstance;
        yield return new WaitForSeconds(duration);
        spriteRenderer.sharedMaterial = originalMaterial;
    }
}