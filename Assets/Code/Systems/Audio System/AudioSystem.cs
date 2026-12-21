using System;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class AudioSystem : MonoBehaviour
{
    public static AudioSystem Instance { get; private set; }

    [Serializable]
    private class ChannelSettings
    {
        public AudioChannel channel;
        [Tooltip("FMOD bus path, e.g. bus:/SFX. Leave empty to ignore this channel.")]
        public string busPath;
        [Range(0f, 1f)] public float volume = 1f;

        public ChannelSettings(AudioChannel channel, string busPath)
        {
            this.channel = channel;
            this.busPath = busPath;
        }
    }

    [Header("Channels")]
    [SerializeField]
    private List<ChannelSettings> channels = new List<ChannelSettings>
    {
        new ChannelSettings(AudioChannel.Master, "bus:/"),
        new ChannelSettings(AudioChannel.Music, "bus:/Music"),
        new ChannelSettings(AudioChannel.Sfx, "bus:/SFX"),
        new ChannelSettings(AudioChannel.Ui, "bus:/UI"),
        new ChannelSettings(AudioChannel.Ambience, "bus:/Ambience"),
    };
    [Tooltip("Remember the volumes between sessions")]
    [SerializeField] private bool savePlayerPrefs = true;

    [Header("Preloading")]
    [Tooltip("Banks whose sample data is loaded at startup, so their first play has no hitch")]
    [SerializeField] private List<AudioBankSO> preloadBanks = new List<AudioBankSO>();

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private const string PrefsPrefix = "audio_volume_";

    private readonly Dictionary<AudioChannel, Bus> buses = new Dictionary<AudioChannel, Bus>();
    private readonly HashSet<AudioChannel> warnedBuses = new HashSet<AudioChannel>();
    private readonly Dictionary<AudioCue, float> lastPlayTimes = new Dictionary<AudioCue, float>();

    private AudioHandle currentMusic;
    private AudioCue currentMusicCue;

    // ------------------------------------------------------------------ lifecycle

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSavedVolumes();
    }

    private void Start()
    {
        ApplyAllVolumes();

        foreach (var bank in preloadBanks)
            PreloadBank(bank);
    }

    private void OnValidate()
    {
        // Moving the sliders in the inspector while playing changes the volume live
        if (Application.isPlaying && Instance == this)
            ApplyAllVolumes();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        Instance = null;

        if (RuntimeManager.IsInitialized)
            currentMusic.Stop(false);
    }

    // ------------------------------------------------------------------ playing sounds

    /// Fire and forget. 2D events ignore the position.
    public void PlayOneShot(SoundRef sound, Vector3 position = default)
    {
        if (!TryResolve(sound, out AudioCue cue) || IsThrottled(cue)) return;

        RuntimeManager.PlayOneShot(cue.eventReference, position);
    }

    public void PlayOneShot(AudioBankSO bank, string id, Vector3 position = default)
        => PlayOneShot(new SoundRef(bank, id), position);

    /// Fire and forget, with an FMOD parameter set before the sound starts (e.g. "Combo" = 3).
    public void PlayOneShot(SoundRef sound, Vector3 position, string parameterName, float parameterValue)
    {
        if (!TryResolve(sound, out AudioCue cue) || IsThrottled(cue)) return;

        StartInstance(cue, position, parameterName, parameterValue);
    }

    /// Plays a sound and returns a handle, for loops or anything you need to stop or change while it plays.
    public AudioHandle Play(SoundRef sound, Vector3 position = default)
    {
        if (!TryResolve(sound, out AudioCue cue) || IsThrottled(cue)) return default;

        return StartInstance(cue, position);
    }

    public AudioHandle Play(AudioBankSO bank, string id, Vector3 position = default)
        => Play(new SoundRef(bank, id), position);

    // ------------------------------------------------------------------ music

    /// Starts a music track. The previous one fades out with the fade-out set on its FMOD event.
    /// Asking for the track that is already playing does nothing, unless restartIfSame is true.
    public AudioHandle PlayMusic(SoundRef music, bool restartIfSame = false)
    {
        if (!TryResolve(music, out AudioCue cue)) return default;

        if (music.bank.Channel != AudioChannel.Music)
            Logger.Warning(showDebugLogs, "AudioSystem",
                $"Bank '{music.bank.name}' is not a Music bank, but it is being used for music.", this);

        if (!restartIfSame && cue == currentMusicCue && currentMusic.IsPlaying)
            return currentMusic;

        StopMusic();

        currentMusic = StartInstance(cue, Vector3.zero);
        currentMusicCue = cue;
        return currentMusic;
    }

    public void StopMusic(bool allowFadeOut = true)
    {
        currentMusic.Stop(allowFadeOut);
        currentMusic = default;
        currentMusicCue = null;
    }

    /// Changes a parameter on the current music, e.g. "Intensity" as the score grows.
    public void SetMusicParameter(string parameterName, float value) => currentMusic.SetParameter(parameterName, value);
    public void SetMusicParameter(string parameterName, string label) => currentMusic.SetParameter(parameterName, label);

    // ------------------------------------------------------------------ global parameters and stopping

    public void SetGlobalParameter(string parameterName, float value)
    {
        if (RuntimeManager.IsInitialized)
            RuntimeManager.StudioSystem.setParameterByName(parameterName, value);
    }

    public void SetGlobalParameter(string parameterName, string label)
    {
        if (RuntimeManager.IsInitialized)
            RuntimeManager.StudioSystem.setParameterByNameWithLabel(parameterName, label);
    }

    /// Stops every playing event, e.g. when going back to the main menu.
    public void StopAll(bool allowFadeOut = false)
    {
        if (!RuntimeManager.IsInitialized) return;

        try
        {
            RuntimeManager.GetBus("bus:/").stopAllEvents(allowFadeOut ? FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
        }
        catch (Exception e)
        {
            Logger.Warning(showDebugLogs, "AudioSystem", $"Could not stop all events: {e.Message}", this);
        }

        currentMusic = default;
        currentMusicCue = null;
    }

    // ------------------------------------------------------------------ preloading

    /// Loads the sample data of every event in the bank, so the first play does not hitch.
    public void PreloadBank(AudioBankSO bank)
    {
        if (bank == null) return;

        foreach (var cue in bank.Cues)
        {
            if (cue == null || cue.eventReference.IsNull) continue;

            try { RuntimeManager.GetEventDescription(cue.eventReference).loadSampleData(); }
            catch (Exception e)
            {
                Logger.Warning(showDebugLogs, "AudioSystem",
                    $"Could not preload '{cue.id}' from '{bank.name}': {e.Message}", this);
            }
        }
    }

    public void UnloadBank(AudioBankSO bank)
    {
        if (bank == null) return;

        foreach (var cue in bank.Cues)
        {
            if (cue == null || cue.eventReference.IsNull) continue;

            try { RuntimeManager.GetEventDescription(cue.eventReference).unloadSampleData(); }
            catch (Exception) { /* already unloaded or FMOD is shutting down */ }
        }
    }

    // ------------------------------------------------------------------ volumes

    public float GetVolume(AudioChannel channel)
    {
        ChannelSettings settings = FindChannel(channel);
        return settings != null ? settings.volume : 1f;
    }

    public void SetVolume(AudioChannel channel, float volume)
    {
        ChannelSettings settings = FindChannel(channel);
        if (settings == null)
        {
            Logger.Warning(showDebugLogs, "AudioSystem", $"No settings for channel {channel}.", this);
            return;
        }

        settings.volume = Mathf.Clamp01(volume);
        ApplyVolume(settings);

        if (savePlayerPrefs)
            PlayerPrefs.SetFloat(PrefsPrefix + channel, settings.volume);
    }

    // Shortcuts for UI sliders and UnityEvents
    public void SetMasterVolume(float volume) => SetVolume(AudioChannel.Master, volume);
    public void SetMusicVolume(float volume) => SetVolume(AudioChannel.Music, volume);
    public void SetSfxVolume(float volume) => SetVolume(AudioChannel.Sfx, volume);
    public void SetUiVolume(float volume) => SetVolume(AudioChannel.Ui, volume);
    public void SetAmbienceVolume(float volume) => SetVolume(AudioChannel.Ambience, volume);

    private ChannelSettings FindChannel(AudioChannel channel)
    {
        foreach (var settings in channels)
            if (settings.channel == channel)
                return settings;

        return null;
    }

    private void LoadSavedVolumes()
    {
        if (!savePlayerPrefs) return;

        foreach (var settings in channels)
        {
            string key = PrefsPrefix + settings.channel;
            if (PlayerPrefs.HasKey(key))
                settings.volume = PlayerPrefs.GetFloat(key, settings.volume);
        }
    }

    private void ApplyAllVolumes()
    {
        foreach (var settings in channels)
            ApplyVolume(settings);
    }

    private void ApplyVolume(ChannelSettings settings)
    {
        if (TryGetBus(settings, out Bus bus))
            bus.setVolume(settings.volume);   // linear 0..1
    }

    private bool TryGetBus(ChannelSettings settings, out Bus bus)
    {
        if (buses.TryGetValue(settings.channel, out bus) && bus.isValid())
            return true;

        if (string.IsNullOrEmpty(settings.busPath) || !RuntimeManager.IsInitialized)
            return false;

        try
        {
            bus = RuntimeManager.GetBus(settings.busPath);
            buses[settings.channel] = bus;
            return true;
        }
        catch (Exception e)
        {
            // Warn once per channel, so dragging a slider doesn't flood the console
            if (warnedBuses.Add(settings.channel))
                Logger.Warning(showDebugLogs, "AudioSystem",
                    $"Bus '{settings.busPath}' for {settings.channel} was not found: {e.Message}", this);

            return false;
        }
    }

    // ------------------------------------------------------------------ internals

    private bool TryResolve(SoundRef sound, out AudioCue cue)
    {
        cue = null;

        // An empty slot is allowed on purpose (not every object needs every sound), so no warning
        if (!sound.IsValid) return false;

        if (!sound.bank.TryGetCue(sound.id, out cue))
        {
            Logger.Warning(showDebugLogs, "AudioSystem",
                $"Bank '{sound.bank.name}' has no cue called '{sound.id}'.", this);
            return false;
        }

        if (cue.eventReference.IsNull)
        {
            Logger.Warning(showDebugLogs, "AudioSystem",
                $"Cue '{sound.id}' in '{sound.bank.name}' has no FMOD event assigned.", this);
            return false;
        }

        return true;
    }

    private bool IsThrottled(AudioCue cue)
    {
        if (cue.minInterval <= 0f) return false;

        float now = Time.unscaledTime;
        if (lastPlayTimes.TryGetValue(cue, out float last) && now - last < cue.minInterval)
            return true;

        lastPlayTimes[cue] = now;
        return false;
    }

    private AudioHandle StartInstance(AudioCue cue, Vector3 position, string parameterName = null, float parameterValue = 0f)
    {
        EventInstance instance = RuntimeManager.CreateInstance(cue.eventReference);
        instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));

        if (!string.IsNullOrEmpty(parameterName))
            instance.setParameterByName(parameterName, parameterValue);

        instance.start();

        // Frees the instance by itself once it stops. The handle stays usable until then,
        // so there is no list of instances to keep or clean up.
        instance.release();

        return new AudioHandle(instance);
    }
}