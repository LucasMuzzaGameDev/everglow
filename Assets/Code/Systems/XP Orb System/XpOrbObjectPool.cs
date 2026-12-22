using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

public class XpOrbObjectPool : MonoBehaviour
{
    public event Action<float> OnXpCollected;

    [Header("Pool")]
    [Tooltip("Throw an exception if we try to return an item already in the pool")]
    [SerializeField] private bool collectionCheck = true;
    [SerializeField] private XpOrb xpOrbPrefab;
    [SerializeField] private int defaultCapacity = 30;
    [SerializeField] private int maxSize = 100;

    [Header("References")]
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Transform player;

    [Header("Merging")]
    [Tooltip("Hard limit of active orbs. Beyond this, new XP is added to the nearest orb")]
    [SerializeField] private int maxActiveOrbs = 400;
    [SerializeField] private float maxOrbValue = 3000f;
    [Tooltip("Orbs within this distance of each other merge. Should be at least one cell size")]
    [SerializeField] private float mergeRadius = 1.5f;


    [Header("Audio")]
    [SerializeField] private SoundRef orbPickUpSound;

    private IObjectPool<XpOrb> pool;
    private readonly Dictionary<Vector3Int, XpOrb> orbsByCell = new Dictionary<Vector3Int, XpOrb>();
    private readonly HashSet<XpOrb> active = new HashSet<XpOrb>();

    public void Spawn(Vector2 worldPos, float value)
    {
        Vector3Int cell = tilemap.WorldToCell(worldPos);

        // 1. Merge into the nearest idle orb within the merge radius
        XpOrb target = FindMergeTarget(worldPos, cell, null);
        if (target != null)
        {
            float moved = Mathf.Min(maxOrbValue - target.Value, value);
            target.AddValue(moved);
            value -= moved;

            if (value <= 0.0001f) return; // fully absorbed, nothing spawned
        }

        // 2. At the active cap: give the XP to the nearest orb instead
        if (active.Count >= maxActiveOrbs)
        {
            XpOrb nearest = FindNearest(worldPos);
            if (nearest != null)
            {
                nearest.AddValue(value);
                return;
            }
        }

        // 3. Otherwise take a new orb from the pool
        XpOrb orb = pool.Get();
        orb.Activate(worldPos, value, cell, player);
        active.Add(orb);
        orbsByCell[cell] = orb; // replaces a full orb, which can't merge anymore anyway
    }

    // Called by an orb that stopped being pulled by the player.
    // Returns true if the orb was fully absorbed and released
    public bool Register(XpOrb orb)
    {
        Vector2 pos = orb.transform.position;
        Vector3Int cell = tilemap.WorldToCell(pos);

        XpOrb target = FindMergeTarget(pos, cell, orb);
        if (target != null)
        {
            float moved = Mathf.Min(maxOrbValue - target.Value, orb.Value);
            target.AddValue(moved);
            orb.AddValue(-moved);

            if (orb.Value <= 0.0001f)
            {
                pool.Release(orb);
                return true;
            }
        }

        orb.SetCell(cell);
        if (!orbsByCell.ContainsKey(cell))
            orbsByCell[cell] = orb;

        return false;
    }

    // Nearest idle orb within the merge radius that still has room
    private XpOrb FindMergeTarget(Vector2 pos, Vector3Int cell, XpOrb exclude)
    {
        float cellSize = Mathf.Min(tilemap.cellSize.x, tilemap.cellSize.y);
        int range = Mathf.Max(1, Mathf.CeilToInt(mergeRadius / cellSize));
        float radiusSqr = mergeRadius * mergeRadius;

        XpOrb best = null;
        float bestDist = float.MaxValue;

        for (int dx = -range; dx <= range; dx++)
        {
            for (int dy = -range; dy <= range; dy++)
            {
                var neighbor = new Vector3Int(cell.x + dx, cell.y + dy, cell.z);

                if (!orbsByCell.TryGetValue(neighbor, out XpOrb candidate)) continue;
                if (candidate == exclude) continue;
                if (candidate.Value >= maxOrbValue) continue; // full, can't take more

                float d = ((Vector2)candidate.transform.position - pos).sqrMagnitude;
                if (d <= radiusSqr && d < bestDist)
                {
                    bestDist = d;
                    best = candidate;
                }
            }
        }

        return best;
    }

    // Called by the orb when it starts flying toward the player
    public void Unregister(XpOrb orb)
    {
        if (orbsByCell.TryGetValue(orb.Cell, out XpOrb registered) && registered == orb)
            orbsByCell.Remove(orb.Cell);
    }

    // Called by the orb when the player touches it
    public void Collect(XpOrb orb)
    {
        OnXpCollected?.Invoke(orb.Value);
        AudioSystem.Instance.Play(orbPickUpSound);
        pool.Release(orb);
    }

    private void Awake()
    {
        pool = new ObjectPool<XpOrb>(CreateXpOrb, OnGetFromPool, OnReleaseToPool,
            OnDestroyPooledObject, collectionCheck, defaultCapacity, maxSize);

        Prewarm();
    }

    private void Prewarm()
    {
        for (int i = 0; i < defaultCapacity; i++)
        {
            XpOrb xpOrb = CreateXpOrb();
            pool.Release(xpOrb); // goes into the pool and gets deactivated
        }
    }

    private XpOrb FindNearest(Vector2 pos)
    {
        XpOrb nearest = null;
        float best = float.MaxValue;

        foreach (XpOrb orb in active)
        {
            float d = ((Vector2)orb.transform.position - pos).sqrMagnitude;
            if (d < best) { best = d; nearest = orb; }
        }

        return nearest;
    }

    private XpOrb CreateXpOrb()
    {
        XpOrb orb = Instantiate(xpOrbPrefab, transform);
        orb.Init(this);
        return orb;
    }

    private void OnGetFromPool(XpOrb orb)
    {
        orb.gameObject.SetActive(true);
    }

    private void OnReleaseToPool(XpOrb orb)
    {
        Unregister(orb);
        active.Remove(orb);
        orb.gameObject.SetActive(false);
    }

    private void OnDestroyPooledObject(XpOrb orb)
    {
        Destroy(orb.gameObject);
    }
}