using System.CommandLine;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.CLI.Commands;

/// <summary>The options that configure execution limits.</summary>
internal sealed class LimitOptions
{
    private const int BytesPerMegabyte = 1024 * 1024;

    // The .NET runtime cannot start reliably below this.
    private const int MinMemoryMegabytes = 32;

    private readonly Option<double> _timeout = new("--timeout")
    {
        Description = "Maximum duration, in seconds.",
        DefaultValueFactory = _ => LuaExecutionLimits.Default.MaxDuration.TotalSeconds,
    };

    private readonly Option<long> _maxInstructions = new("--max-instructions")
    {
        Description = "Maximum number of Lua instructions.",
        DefaultValueFactory = _ => LuaExecutionLimits.Default.MaxInstructions,
    };

    private readonly Option<int> _maxMemory = new("--max-memory")
    {
        Description = "Maximum heap size of the sandbox process, in megabytes.",
        DefaultValueFactory = _ => 512,
    };

    public LimitOptions()
    {
        _timeout.Validators.Add(result => Require(result, result.GetValueOrDefault<double>() is > 0 and <= 86_400, "must be between 0 and 86400"));
        _maxInstructions.Validators.Add(result => Require(result, result.GetValueOrDefault<long>() > 0, "must be positive"));
        _maxMemory.Validators.Add(result => Require(
            result,
            result.GetValueOrDefault<int>() >= MinMemoryMegabytes,
            $"must be at least {MinMemoryMegabytes}"));
    }

    public void AddTo(Command command)
    {
        command.Options.Add(_timeout);
        command.Options.Add(_maxInstructions);
        command.Options.Add(_maxMemory);
    }

    public LuaExecutionLimits GetLimits(ParseResult parseResult) => new()
    {
        MaxDuration = TimeSpan.FromSeconds(parseResult.GetValue(_timeout)),
        MaxInstructions = parseResult.GetValue(_maxInstructions),
    };

    public IScriptExecutor CreateSandbox(ParseResult parseResult) =>
        Infrastructure.CliServices.CreateSandbox((long)parseResult.GetValue(_maxMemory) * BytesPerMegabyte);

    private static void Require(System.CommandLine.Parsing.OptionResult result, bool isValid, string requirement)
    {
        if (!isValid)
        {
            result.AddError($"Option '{result.Option.Name}' {requirement}.");
        }
    }
}
