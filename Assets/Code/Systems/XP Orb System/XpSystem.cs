using System;
using UnityEngine;

public class XpSystem : MonoBehaviour
{
    public event Action<int> OnLevelUp;
    public event Action<float, float> OnXpChanged; // current XP, XP needed for the next level

    public int Level { get; private set; } = 1;
    public float CurrentXp { get; private set; }
    public float XpToNext => curve.XpToNext(Level);

    [SerializeField] private XpCurve curve;
    [SerializeField] private XpOrbObjectPool orbPool;

    private void OnEnable() => orbPool.OnXpCollected += AddXp;
    private void OnDisable() => orbPool.OnXpCollected -= AddXp;

    private void Start()
    {
        CurrentXp = 0;
    }

    public void AddXp(float amount)
    {
        CurrentXp += amount;

        // A while loop, since a big merged orb can give several levels at once
        while (CurrentXp >= XpToNext)
        {
            CurrentXp -= XpToNext; // leftover carries into the next level
            Level++;
            OnLevelUp?.Invoke(Level);
        }

        OnXpChanged?.Invoke(CurrentXp, XpToNext);
    }
}