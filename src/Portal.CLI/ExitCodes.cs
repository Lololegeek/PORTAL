namespace Portal.CLI;

/// <summary>The exit codes of the command line.</summary>
internal static class ExitCodes
{
    public const int Success = 0;

    /// <summary>The script, test or check ran and failed.</summary>
    public const int Failure = 1;

    /// <summary>The command line is invalid, or an input file cannot be read.</summary>
    public const int InvalidUsage = 2;

    /// <summary>The sandbox stopped the script.</summary>
    public const int LimitExceeded = 3;

    /// <summary>PORTAL itself failed.</summary>
    public const int InternalError = 4;
}
