using Portal.Runtime.Abstractions;

namespace Portal.GMod.Utilities;

/// <summary>
/// Provides <c>sound.Add</c>. Sound definitions are accepted but not kept: nothing plays without an audio device.
/// </summary>
public sealed class SoundLibrary : ILuaLibrary
{
    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Register("sound.Add", _ => []);
    }
}
