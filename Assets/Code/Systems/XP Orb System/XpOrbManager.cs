using System;
using System.Collections.Generic;
using UnityConsole;
using UnityEngine;

public class XpOrbManager : MonoBehaviour
{
    public static XpOrbManager Instance { get; private set; }
    public event Action<float> OnXpCollected;

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject orbPrefab; // root with a "Visual" child

    [Header("Pickup")]
    [SerializeField] private float pickupRadius = 0.5f;
    [SerializeField] private float magnetRadius = 3f;
    [SerializeField] private float magnetSpeed = 12f;

    [Header("Merging")]
    [SerializeField] private int maxOrbs = 400;
    [Tooltip("Orbs closer than roughly this distance get merged")]
    [SerializeField] private float mergeCellSize = 1f;
    [SerializeField] private float mergeInterval = 0.25f;

    [Header("Size by Value")]
    [Tooltip("XP value of a normal single orb")]
    [SerializeField] private float baseValue = 1f;
    [SerializeField] private float maxScale = 2.5f;
    [Tooltip("Scale added each time the value doubles")]
    [SerializeField] private float scalePerDoubling = 0.25f;

    private struct Orb
    {
        public Vector2 pos;
        public float value;
        public Transform view;
    }

    private Orb[] orbs;
    private int count;
    private float mergeTimer;

    private readonly Stack<Transform> pool = new Stack<Transform>();
    private readonly Dictionary<Vector2Int, int> grid = new Dictionary<Vector2Int, int>();

    private void Awake()
    {
        Instance = this;
        orbs = new Orb[maxOrbs];
    }


    [ConsoleCommand("orb_spawn")]
    public void SpawnTest()
    {
        Spawn(new Vector2(-2, 0), 5);
    }

    public void Spawn(Vector2 pos, float value)
    {
        // At the cap: add the value to the nearest orb instead of spawning
        if (count == maxOrbs)
        {
            int nearest = 0;
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                float d = (orbs[i].pos - pos).sqrMagnitude;
                if (d < best) { best = d; nearest = i; }
            }

            orbs[nearest].value += value;
            ApplyScale(ref orbs[nearest]);
            return;
        }

        Transform view = pool.Count > 0 ? pool.Pop() : Instantiate(orbPrefab.transform, transform);
        view.position = pos;
        view.gameObject.SetActive(true);

        var orb = new Orb { pos = pos, value = value, view = view };
        ApplyScale(ref orb);
        orbs[count++] = orb;
    }

    private void Update()
    {
        UpdateOrbs();

        mergeTimer += Time.deltaTime;
        if (mergeTimer >= mergeInterval)
        {
            mergeTimer = 0f;
            MergePass();
        }
    }

    private void UpdateOrbs()
    {
        Vector2 playerPos = player.position;
        float dt = Time.deltaTime;
        float pickupSqr = pickupRadius * pickupRadius;
        float magnetSqr = magnetRadius * magnetRadius;

        for (int i = count - 1; i >= 0; i--)
        {
            Vector2 toPlayer = playerPos - orbs[i].pos;
            float sqr = toPlayer.sqrMagnitude;

            if (sqr <= pickupSqr)
            {
                OnXpCollected?.Invoke(orbs[i].value);
                Release(orbs[i].view);
                orbs[i] = orbs[--count]; // swap-remove
                continue;
            }

            if (sqr <= magnetSqr)
            {
                orbs[i].pos += toPlayer.normalized * (magnetSpeed * dt);
                orbs[i].view.position = orbs[i].pos;
            }
        }
    }

    // One pass over the array: orbs sharing a grid cell merge into the first one
    private void MergePass()
    {
        if (count < 2) return;

        grid.Clear();
        Vector2 playerPos = player.position;
        float magnetSqr = magnetRadius * magnetRadius;
        int write = 0;

        for (int read = 0; read < count; read++)
        {
            Orb orb = orbs[read];

            // Orbs already flying toward the player are left alone
            bool beingPulled = (playerPos - orb.pos).sqrMagnitude <= magnetSqr;

            if (!beingPulled)
            {
                var cell = new Vector2Int(
                    Mathf.FloorToInt(orb.pos.x / mergeCellSize),
                    Mathf.FloorToInt(orb.pos.y / mergeCellSize));

                if (grid.TryGetValue(cell, out int target))
                {
                    orbs[target].value += orb.value;
                    ApplyScale(ref orbs[target]);
                    Release(orb.view);
                    continue; // dropped, so write doesn't advance
                }

                grid[cell] = write;
            }

            orbs[write++] = orb;
        }

        count = write;
    }

    private void ApplyScale(ref Orb orb)
    {
        float doublings = Mathf.Log(Mathf.Max(orb.value, baseValue) / baseValue, 2f);
        float s = Mathf.Min(1f + doublings * scalePerDoubling, maxScale);
        orb.view.localScale = Vector3.one * s;
    }

    private void Release(Transform view)
    {
        view.gameObject.SetActive(false);
        pool.Push(view);
    }
}