namespace Portal.Runtime.Abstractions;

/// <summary>Classifies an error.</summary>
public enum LuaErrorKind
{
    /// <summary>The source could not be compiled.</summary>
    Syntax,

    /// <summary>The script raised an error while running.</summary>
    Runtime,

    /// <summary>The script called a Garry's Mod API that PORTAL does not implement.</summary>
    UnsupportedApi,

    /// <summary>The script exceeded an execution limit.</summary>
    LimitExceeded,

    /// <summary>The process hosting the script was killed or crashed.</summary>
    SandboxTerminated,
}
