namespace Portal.Runtime.Abstractions;

/// <summary>The services a Lua environment offers to host libraries.</summary>
public interface ILuaExecutionContext
{
    /// <summary>The script responsible for the code currently running, if any.</summary>
    ILuaScript? CurrentScript { get; }

    /// <summary>Creates an empty table.</summary>
    ILuaTable CreateTable();

    /// <summary>Wraps a host object so that Lua code can hold it.</summary>
    /// <param name="value">The object.</param>
    /// <param name="metatable">The metatable that defines what Lua code can do with it.</param>
    ScriptValue CreateUserData(object value, ILuaTable metatable);

    /// <summary>Exposes a host function to Lua.</summary>
    /// <param name="name">The name used in error messages.</param>
    /// <param name="function">The implementation.</param>
    ILuaFunction CreateFunction(string name, HostFunction function);

    /// <summary>Compiles Lua source without running it.</summary>
    /// <param name="name">The name used in error messages.</param>
    /// <param name="source">The Lua source.</param>
    /// <exception cref="LuaExecutionException">The source has a syntax error.</exception>
    ILuaFunction Compile(string name, string source);

    /// <summary>Reads a global variable without running metamethods.</summary>
    /// <param name="name">The variable name.</param>
    ScriptValue GetGlobal(string name);

    /// <summary>Writes a global variable without running metamethods.</summary>
    /// <param name="name">The variable name.</param>
    /// <param name="value">The value.</param>
    void SetGlobal(string name, ScriptValue value);

    /// <summary>Evaluates <c>target[key]</c>, including metamethods.</summary>
    /// <param name="target">The value to index.</param>
    /// <param name="key">The key.</param>
    /// <exception cref="LuaExecutionException">The value cannot be indexed.</exception>
    ScriptValue Index(ScriptValue target, string key);

    /// <summary>Runs host code so that whatever it registers is attributed to the given script.</summary>
    /// <typeparam name="T">The result type.</typeparam>
    /// <param name="script">The responsible script.</param>
    /// <param name="action">The code to run.</param>
    T RunAs<T>(ILuaScript? script, Func<T> action);

    /// <summary>Writes to the captured output.</summary>
    /// <param name="text">The text. Nothing is added to it.</param>
    void Write(string text);

    /// <summary>Records an error that does not stop the execution.</summary>
    /// <param name="error">The error.</param>
    void ReportError(LuaError error);

    /// <summary>Counts host work against the instruction limit.</summary>
    /// <param name="instructions">The equivalent number of Lua instructions.</param>
    void Charge(long instructions);
}
