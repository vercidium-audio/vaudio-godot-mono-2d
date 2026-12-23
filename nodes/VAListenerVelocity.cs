// Human-created

namespace vaudio_godot_mono;

// Vector2 here, so it can't be in common/nodes/VAListener.cs
public partial class VAListener
{
    /// <summary>
    /// How fast the listener is moving, in world units per second, for the doppler effect.<br/>
    /// This does not move the listener, and is not calculated from its movement, so you must set it yourself.<br/>
    /// See also <see cref="VAWorld.DopplerScale"/>
    /// </summary>
    [Export]
    public Vector2 Velocity { get; set; }
}
