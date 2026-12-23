// Human-created

namespace vaudio_godot_mono;

public static class VAVoiceExtensions
{
    public static void SetPosition(this VAVoice voice, Vector2 position) => voice.SetPosition(new Vector3(position.X, position.Y, 0));
    public static void SetVelocity(this VAVoice voice, Vector2 velocity) => voice.SetVelocity(new Vector3(velocity.X, velocity.Y, 0));
}
