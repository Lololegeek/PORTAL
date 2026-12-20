using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Networking;

/// <summary>Named values that the server shares with the clients. Names are byte strings.</summary>
internal sealed class NetworkVariables
{
    private readonly Dictionary<string, ScriptValue> _values = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ILuaFunction> _proxies = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, ScriptValue> Values => _values;

    /// <summary>Gets a value, or <c>nil</c>.</summary>
    public ScriptValue Get(string name) => _values.GetValueOrDefault(name);

    /// <summary>Changes a value. Setting <c>nil</c> removes it.</summary>
    public void Set(string name, ScriptValue value)
    {
        if (value.IsNil)
        {
            _values.Remove(name);
        }
        else
        {
            _values[name] = value;
        }
    }

    /// <summary>Gets the function to call when a value changes, if any.</summary>
    public ILuaFunction? GetProxy(string name) => _proxies.GetValueOrDefault(name);

    public void SetProxy(string name, ILuaFunction proxy) => _proxies[name] = proxy;

    public void Clear()
    {
        _values.Clear();
        _proxies.Clear();
    }
}
