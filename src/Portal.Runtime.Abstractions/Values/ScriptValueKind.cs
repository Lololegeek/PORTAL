namespace Portal.Runtime.Abstractions;

/// <summary>Identifies the Lua type carried by a <see cref="ScriptValue"/>.</summary>
public enum ScriptValueKind
{
    /// <summary>The absence of a value.</summary>
    Nil,

    /// <summary>A boolean.</summary>
    Boolean,

    /// <summary>A double precision number.</summary>
    Number,

    /// <summary>A byte string.</summary>
    String,

    /// <summary>A table.</summary>
    Table,

    /// <summary>A callable function.</summary>
    Function,

    /// <summary>A host object.</summary>
    UserData,

    /// <summary>A value only the engine understands, such as a coroutine.</summary>
    Opaque,
}
