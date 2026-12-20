using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Networking;

/// <summary>A type of network variable.</summary>
/// <param name="Name">The end of the names of its functions, such as <c>Int</c> in <c>SetNWInt</c>.</param>
/// <param name="Read">Reads the argument that holds the value to store.</param>
/// <param name="Accepts">Whether a stored value has this type.</param>
/// <param name="CreateDefault">Creates the value of a variable that was not set.</param>
internal sealed record NetworkType(
    string Name,
    Func<HostCallArguments, int, ScriptValue> Read,
    Func<ScriptValue, bool> Accepts,
    Func<ScriptValue> CreateDefault);
