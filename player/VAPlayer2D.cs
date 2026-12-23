// Human-reviewed

namespace vaudio_godot_mono;

[Tool]
public partial class VAPlayer2D : VAPlayer
{
    float _maxDistance = 100;
    float _referenceDistance = 8;
    float _rolloffFactor = 1;
    Vector2 _velocity;

    /// <summary>The max distance that the sound can be heard at. Also affected by the falloff model in <see cref="VAAudioBackend"/></summary>
    [Export]
    public float MaxDistance
    {
        get => _maxDistance;
        set => UpdateProperty(ref _maxDistance, MathF.Max(0, value), (v, voice) => voice.SetMaxDistance(v));
    }

    /// <summary>The distance that sound volume falloff starts at</summary>
    [Export]
    public float ReferenceDistance
    {
        get => _referenceDistance;
        set => UpdateProperty(ref _referenceDistance, MathF.Max(0, value), (v, voice) => voice.SetReferenceDistance(v));
    }

    /// <summary>How quickly the sound attenuates with distance beyond ReferenceDistance. Higher values fall off faster</summary>
    [Export(PropertyHint.Range, "0.0,10.0,0.1,or_greater")]
    public float RolloffFactor
    {
        get => _rolloffFactor;
        set => UpdateProperty(ref _rolloffFactor, value, (v, voice) => voice.SetRolloff(v));
    }

    /// <summary>
    /// How fast the listener is moving, in world units per second, for the doppler effect.<br/>
    /// This does not move the listener, and is not calculated from its movement, so you must set it yourself.<br/>
    /// See also <see cref="VAWorld.DopplerScale"/>
    /// </summary>
    [Export]
    public Vector2 Velocity
    {
        get => _velocity;
        set => UpdateProperty(ref _velocity, value, (v, voice) => voice.SetVelocity(v));
    }

    protected override void ConfigureVoice(VAVoice voice)
    {
        voice.SetMaxDistance(MaxDistance);
        voice.SetReferenceDistance(ReferenceDistance);
        voice.SetRolloff(RolloffFactor);
        voice.SetPosition(GlobalPosition);
        voice.SetVelocity(Velocity);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (Engine.IsEditorHint())
            return;

        foreach (var voice in voices)
            voice.SetPosition(GlobalPosition);
    }
}
