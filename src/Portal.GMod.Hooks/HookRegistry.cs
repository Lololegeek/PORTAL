using System.Diagnostics.CodeAnalysis;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Hooks;

/// <summary>
/// Stores hooks in insertion order. Replacing a hook keeps its position, so the order is deterministic.
/// </summary>
public sealed class HookRegistry
{
    private readonly Dictionary<string, List<HookRegistration>> _events = new(StringComparer.Ordinal);

    /// <summary>The names of the events that have at least one hook, as Lua byte strings.</summary>
    public IReadOnlyCollection<string> EventNames => _events.Keys;

    /// <summary>Adds a hook, replacing the one with the same event and identifier.</summary>
    /// <param name="registration">The hook.</param>
    public void Add(HookRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);

        if (!_events.TryGetValue(registration.EventName, out var hooks))
        {
            hooks = [];
            _events.Add(registration.EventName, hooks);
        }

        var index = hooks.FindIndex(hook => hook.Identifier == registration.Identifier);
        if (index < 0)
        {
            hooks.Add(registration);
        }
        else
        {
            hooks[index] = registration;
        }
    }

    /// <summary>Removes a hook.</summary>
    /// <param name="eventName">The event.</param>
    /// <param name="identifier">The identifier.</param>
    /// <returns>Whether the hook existed.</returns>
    public bool Remove(string eventName, ScriptValue identifier)
    {
        if (!_events.TryGetValue(eventName, out var hooks))
        {
            return false;
        }

        var removed = hooks.RemoveAll(hook => hook.Identifier == identifier) > 0;
        if (hooks.Count == 0)
        {
            _events.Remove(eventName);
        }

        return removed;
    }

    /// <summary>Removes every hook added by a script.</summary>
    /// <param name="owner">The script.</param>
    public void RemoveOwnedBy(ILuaScript owner)
    {
        foreach (var (eventName, hooks) in _events.ToArray())
        {
            hooks.RemoveAll(hook => ReferenceEquals(hook.Owner, owner));
            if (hooks.Count == 0)
            {
                _events.Remove(eventName);
            }
        }
    }

    /// <summary>Removes every hook.</summary>
    public void Clear() => _events.Clear();

    /// <summary>Copies the hooks of an event, so callers can iterate while callbacks modify the registry.</summary>
    /// <param name="eventName">The event.</param>
    public IReadOnlyList<HookRegistration> GetHooks(string eventName) =>
        _events.TryGetValue(eventName, out var hooks) ? [.. hooks] : [];

    /// <summary>Finds the current registration of a hook.</summary>
    /// <param name="eventName">The event.</param>
    /// <param name="identifier">The identifier.</param>
    /// <param name="registration">The hook, or <see langword="null"/>.</param>
    public bool TryGet(
        string eventName,
        ScriptValue identifier,
        [NotNullWhen(true)] out HookRegistration? registration)
    {
        registration = _events.TryGetValue(eventName, out var hooks)
            ? hooks.Find(hook => hook.Identifier == identifier)
            : null;
        return registration is not null;
    }
}
