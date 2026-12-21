using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A named group of sounds for one situation: UI, music, placement SFX, ambience...
/// This is NOT an FMOD bank file. FMOD banks hold the audio data, this asset decides which events the game uses.
/// </summary>
[CreateAssetMenu(menuName = "Game/Audio/Audio Bank", fileName = "AudioBank_")]
public class AudioBankSO : ScriptableObject
{
    public AudioChannel Channel => channel;
    public IReadOnlyList<AudioCue> Cues => cues;

    [Tooltip("Which channel this bank belongs to. The routing itself is done on the event in FMOD Studio; " +
             "this is used for validation (e.g. PlayMusic warns if the bank is not a Music bank).")]
    [SerializeField] private AudioChannel channel = AudioChannel.Sfx;
    [SerializeField] private List<AudioCue> cues = new List<AudioCue>();

    private Dictionary<string, AudioCue> lookup;

    private void OnEnable() => lookup = null;

    public bool TryGetCue(string id, out AudioCue cue)
    {
        cue = null;
        if (string.IsNullOrEmpty(id)) return false;

        if (lookup == null) BuildLookup();
        return lookup.TryGetValue(id, out cue);
    }

    public string[] GetIds()
    {
        var ids = new List<string>(cues.Count);
        foreach (var cue in cues)
            if (cue != null && !string.IsNullOrEmpty(cue.id))
                ids.Add(cue.id);
        return ids.ToArray();
    }

    private void BuildLookup()
    {
        lookup = new Dictionary<string, AudioCue>(cues.Count);

        foreach (var cue in cues)
        {
            if (cue == null || string.IsNullOrEmpty(cue.id)) continue;
            if (!lookup.ContainsKey(cue.id))
                lookup.Add(cue.id, cue);   // the first one wins, OnValidate warns about duplicates
        }
    }

    private void OnValidate()
    {
        lookup = null;

        var seen = new HashSet<string>();
        foreach (var cue in cues)
        {
            if (cue == null) continue;

            if (string.IsNullOrWhiteSpace(cue.id))
            {
                Debug.LogWarning($"[{name}] A cue has an empty id.", this);
                continue;
            }

            if (!seen.Add(cue.id))
                Debug.LogWarning($"[{name}] Duplicate cue id '{cue.id}'.", this);
        }
    }
}