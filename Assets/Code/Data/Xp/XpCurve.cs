using System.Text;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/XP Curve")]
public class XpCurve : ScriptableObject
{
    [Tooltip("XP needed to go from level 1 to 2")]
    [SerializeField] private float baseXp = 5f;

    [Tooltip("Flat XP added for each level. Keeps early levels steady")]
    [SerializeField] private float linearGrowth = 8f;

    [Tooltip("Scales the power term. Makes later levels slow down")]
    [SerializeField] private float powerScale = 0.5f;

    [Tooltip("1 = no extra curve. 1.5 to 2 = clearly slower late levels")]
    [SerializeField, Min(1f)] private float exponent = 1.8f;

    // XP needed to go from `level` to `level + 1`
    public float XpToNext(int level)
    {
        int n = Mathf.Max(level - 1, 0);
        return baseXp + linearGrowth * n + powerScale * Mathf.Pow(n, exponent);
    }

    [ContextMenu("Print First 40 Levels")]
    private void PrintTable()
    {
        var sb = new StringBuilder("Level | XP to next | Total XP\n");
        float total = 0f;

        for (int level = 1; level <= 40; level++)
        {
            float needed = XpToNext(level);
            total += needed;
            sb.AppendLine($"{level} | {needed:F0} | {total:F0}");
        }

        Debug.Log(sb.ToString());
    }
}