using System;
using FMODUnity;
using UnityEngine;

/// <summary>
/// One sound inside an AudioBankSO: a name plus the FMOD event that plays for it.
/// </summary>
[Serializable]
public class AudioCue
{
    [Tooltip("Unique name inside this bank, e.g. place_decoration")]
    public string id;

    public EventReference eventReference;

    [Tooltip("Minimum seconds between two plays of this cue. Stops spam, e.g. placing lights quickly. 0 = no limit.")]
    [Min(0f)] public float minInterval;

    [TextArea(1, 3)] public string notes;
}