using System;
using UnityEngine;

[Serializable]
public struct OrbTier
{
    [Tooltip("Orbs up to and including this value use this tier")]
    public float upToValue;
    public Color color;
    public float scale;
}