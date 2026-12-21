using System;
using UnityEngine;

/// <summary>
/// A reference to one cue of one bank. Put it on any script or ScriptableObject:
/// [SerializeField] private SoundRef placeSound;
/// In the inspector you pick the bank, then choose the cue from a dropdown (no typos).
/// </summary>
[Serializable]
public struct SoundRef
{
    public AudioBankSO bank;
    public string id;

    public SoundRef(AudioBankSO bank, string id)
    {
        this.bank = bank;
        this.id = id;
    }

    public bool IsValid => bank != null && !string.IsNullOrEmpty(id);

    public void PlayOneShot() => PlayOneShot(Vector3.zero);

    public void PlayOneShot(Vector3 position)
    {
        if (AudioSystem.Instance != null)
            AudioSystem.Instance.PlayOneShot(this, position);
    }

    /// Plays it and gives you a handle to stop it or change its parameters (loops, music, ambience).
    public AudioHandle Play(Vector3 position = default)
    {
        return AudioSystem.Instance != null ? AudioSystem.Instance.Play(this, position) : default;
    }
}