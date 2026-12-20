# Building

## Requirements

- The .NET 8 SDK, version 8.0.400 or a later 8.0 release. `global.json` selects it when several are installed.
- Windows or Linux. CI tests both.

Microsoft ended support for .NET 8 in November 2026. The projects still target it, as it was the starting point of
the project. Moving to a supported version means changing `TargetFramework` in `Directory.Build.props`, `global.json`
and the SDK version in the CI workflow.

## Commands

```shell
dotnet build
dotnet test
dotnet format --verify-no-changes
```

Warnings are errors. Package versions are in `Directory.Packages.props`.

## Tests

| Project | Covers |
| --- | --- |
| `Portal.Runtime.Tests` | Execution, life cycle, limits, sandbox, host functions, corrections to the engine |
| `Portal.GMod.Tests` | GLua syntax, types, utilities, hooks, timers, JSON, files, entities, gamemodes, `net`, realms, `include`, `IsValid`, API catalog |
| `Portal.Integration.Tests` | The real command line and worker process |

The scripts in `samples/lua` are also tests: `portal runtime test samples/lua` compares what each one prints with the
`.expected.txt` file next to it. The scripts in `samples/sandbox` fail on purpose.
