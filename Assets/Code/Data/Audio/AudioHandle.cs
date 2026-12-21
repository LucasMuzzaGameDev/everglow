using FMOD.Studio;

/// <summary>
/// Control over a playing sound. It becomes invalid by itself once the sound has finished and been freed,
/// so it is always safe to call: every method does nothing on an invalid handle.
/// </summary>
public readonly struct AudioHandle
{
    private readonly EventInstance instance;

    public AudioHandle(EventInstance instance)
    {
        this.instance = instance;
    }

    public bool IsValid => instance.isValid();

    public bool IsPlaying
    {
        get
        {
            if (!instance.isValid()) return false;

            instance.getPlaybackState(out PLAYBACK_STATE state);
            return state != PLAYBACK_STATE.STOPPED;
        }
    }

    public void Stop(bool allowFadeOut = true)
    {
        if (!instance.isValid()) return;
        instance.stop(allowFadeOut ? STOP_MODE.ALLOWFADEOUT : STOP_MODE.IMMEDIATE);
    }

    public void SetPaused(bool paused)
    {
        if (instance.isValid()) instance.setPaused(paused);
    }

    public void SetVolume(float volume)
    {
        if (instance.isValid()) instance.setVolume(volume);
    }

    public void SetParameter(string name, float value)
    {
        if (instance.isValid()) instance.setParameterByName(name, value);
    }

    public void SetParameter(string name, string label)
    {
        if (instance.isValid()) instance.setParameterByNameWithLabel(name, label);
    }
}