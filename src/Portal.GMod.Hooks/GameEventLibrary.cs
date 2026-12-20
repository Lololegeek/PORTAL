using Portal.Runtime.Abstractions;

namespace Portal.GMod.Hooks;

/// <summary>
/// Provides <c>gameevent.Listen</c>. The engine fires game events and a simulated server never does, so a listener is
/// accepted and nothing is fired.
/// </summary>
public sealed class GameEventLibrary : ILuaLibrary
{
    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Register("gameevent.Listen", arguments =>
        {
            arguments.GetString(0);
            return [];
        });
    }
}
