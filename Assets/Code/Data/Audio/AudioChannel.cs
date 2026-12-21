/// <summary>
/// The volume channels of the game. Each one maps to an FMOD bus (the path is set on the AudioSystem).
/// </summary>
public enum AudioChannel
{
    Master,
    Music,
    Sfx,
    Ui,
    Ambience
}