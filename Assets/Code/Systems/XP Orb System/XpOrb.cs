using UnityEngine;

public class XpOrb : MonoBehaviour
{
    public float Value => value;
    public Vector3Int Cell { get; private set; }

    [SerializeField] private OrbTier[] orbTiers;

    [Header("Pickup")]
    [SerializeField] private float pickupRadius = 0.5f;
    [SerializeField] private float magnetRadius = 3f;
    [SerializeField] private float magnetSpeed = 12f;

    private XpOrbObjectPool owner;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private float value;
    private bool magnetized;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    // Once, when the pool creates the object
    public void Init(XpOrbObjectPool owner)
    {
        this.owner = owner;
    }

    // Every time it comes out of the pool, which resets all state
    public void Activate(Vector2 position, float newValue, Vector3Int cell, Transform target)
    {
        transform.position = position;
        value = newValue;
        Cell = cell;
        player = target;
        magnetized = false;
        ApplyTier();
    }

    public void AddValue(float amount)
    {
        value += amount;
        ApplyTier();
    }

    public void SetCell(Vector3Int cell) => Cell = cell;

    private void Update()
    {
        if (player == null) return;

        Vector2 toPlayer = (Vector2)player.position - (Vector2)transform.position;
        float sqr = toPlayer.sqrMagnitude;

        if (sqr <= pickupRadius * pickupRadius)
        {
            owner.Collect(this);
            return;
        }

        if (sqr <= magnetRadius * magnetRadius)
        {
            if (!magnetized)
            {
                magnetized = true;
                owner.Unregister(this); // no longer a merge target
            }

            transform.position += (Vector3)(toPlayer.normalized * (magnetSpeed * Time.deltaTime));
        }
        else if (magnetized)
        {
            // The player moved out of range: become a merge target again
            magnetized = false;
            owner.Register(this);
        }
    }

    private void ApplyTier()
    {
        if (orbTiers == null || orbTiers.Length == 0) return;

        OrbTier tier = orbTiers[orbTiers.Length - 1]; // above every limit, use the last tier

        for (int i = 0; i < orbTiers.Length; i++)
        {
            if (value <= orbTiers[i].upToValue)
            {
                tier = orbTiers[i];
                break;
            }
        }

        transform.localScale = Vector3.one * tier.scale;
        spriteRenderer.color = tier.color;
    }
}