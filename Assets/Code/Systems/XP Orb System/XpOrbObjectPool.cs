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
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 100;

    [Header("References")]
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Transform player;

    [Header("Merging")]
    [Tooltip("Hard limit of active orbs. Beyond this, new XP is added to the nearest orb")]
    [SerializeField] private int maxActiveOrbs = 400;
    [SerializeField] private float maxOrbValue = 3000f;


    [Header("Audio")]
    [SerializeField] private SoundRef orbPickUpSound;

    private IObjectPool<XpOrb> pool;
    private readonly Dictionary<Vector3Int, XpOrb> orbsByCell = new Dictionary<Vector3Int, XpOrb>();
    private readonly HashSet<XpOrb> active = new HashSet<XpOrb>();

    private void Awake()
    {
        pool = new ObjectPool<XpOrb>(CreateXpOrb, OnGetFromPool, OnReleaseToPool,
            OnDestroyPooledObject, collectionCheck, defaultCapacity, maxSize);
    }

    public void Spawn(Vector2 worldPos, float value)
    {
        Vector3Int cell = tilemap.WorldToCell(worldPos);

        // 1. Merge into the idle orb sitting in this cell
        if (orbsByCell.TryGetValue(cell, out XpOrb target))
        {
            float moved = Mathf.Min(maxOrbValue - target.Value, value);
            if (moved > 0f)
            {
                target.AddValue(moved);
                value -= moved;
            }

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