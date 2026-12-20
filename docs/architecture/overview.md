# Architecture

## Projects

| Project | Responsibility |
| --- | --- |
| `Portal.Runtime.Abstractions` | Engine-neutral contracts: runtime, scripts, values, limits, errors, host libraries |
| `Portal.Runtime.Lua` | Implements the contracts with Lua-CSharp; in-process limits and library allowlist |
| `Portal.Runtime.Sandbox` | Runs a script in a separate process and kills it when needed |
| `Portal.GMod.Syntax` | Translates GLua syntax to standard Lua |
| `Portal.GMod.Hooks` | Hook registry, dispatch and the `hook` library |
| `Portal.GMod.Timers` | Virtual clock, timer scheduler, the `timer` library and time functions |
| `Portal.GMod.Types` | Metatable registry, `Vector` and `Angle` |
| `Portal.GMod.Json` | `util.TableToJSON` and `util.JSONToTable` |
| `Portal.GMod.Files` | The `file` library, search paths and the mounts that hold files, in memory or on the disk |
| `Portal.GMod.Entities` | Entities, scripted classes, players, teams, network variables, and the interfaces of the game behind them |
| `Portal.GMod.Networking` | The `net` library, message names, and the transport between a server and its clients |
| `Portal.GMod.Gamemodes` | Gamemodes, the files of entities and weapons, and the start of a server |
| `Portal.GMod.Commands` | ConVars, `concommand`, `cvars`, and the command line and console of a simulated server |
| `Portal.GMod.Database` | The `sql` library and `PData` over an in-memory SQLite database, with an authorizer that refuses `ATTACH` and `PRAGMA` |
| `Portal.GMod.Utilities` | `Color`, `list`, `baseclass`, `bit`, console functions, additions to `string`, `table` and `math` |
| `Portal.GMod.API` | Assembles the compatibility layer; API catalog, realms, `IsValid`, `include`, unsupported functions |
| `Portal.Core` | Use cases: run a script, simulate a server with its clients, start a server directory, run a directory of tests, check the installation |
| `Portal.CLI` | Command line |

## Dependencies

```
Portal.CLI ──> Portal.Core ──> Portal.GMod.API ──> Portal.GMod.Hooks ───┐
    │               │                 ├──────────> Portal.GMod.Timers ──┤
    │               │                 ├──────────> Portal.GMod.Types ───┤
    │               │                 ├──────────> Portal.GMod.Json ────┤
    │               │                 ├──────────> Portal.GMod.Files ───┤
    │               │                 ├──────────> Portal.GMod.Entities ─┤
    │               │                 ├──────────> Portal.GMod.Networking ┤
    │               │                 ├──────────> Portal.GMod.Gamemodes ┤
    │               │                 ├──────────> Portal.GMod.Utilities ┤
    │               │                 └──────────> Portal.GMod.Syntax ──┤
    │               └────────> Portal.Runtime.Sandbox ──────────────────┤
    └────────────────────────> Portal.Runtime.Lua ──────────────────────┴──> Portal.Runtime.Abstractions
```

`Portal.GMod.Json` and `Portal.GMod.Files` also use `Portal.GMod.Types`. `Portal.GMod.Entities` uses
`Portal.GMod.Types`, `Portal.GMod.Timers`, `Portal.GMod.Hooks` and `Portal.GMod.Utilities`. `Portal.GMod.Networking`
uses `Portal.GMod.Entities`, `Portal.GMod.Hooks`, `Portal.GMod.Types` and `Portal.GMod.Utilities`. `Portal.GMod.Gamemodes`
uses the timers, the hooks and the utilities. It calls entity classes by the names of their Lua
libraries, and reads files through `IScriptFiles`.

Libraries install in the order listed in `GModEnvironment`. Those in the `Scripts` directories of
`Portal.GMod.Utilities`, `Portal.GMod.Entities`, `Portal.GMod.Networking` and `Portal.GMod.Gamemodes` are
written in GLua, embedded in the assembly and compiled like any script. They can use everything installed before them.

Two rules keep the engine and the game replaceable:

- Only `Portal.Runtime.Lua` references the Lua engine. The Garry's Mod layer sees `ScriptValue`, `ILuaFunction`,
  `ILuaTable` and `ILuaUserData`.
- No project references s&box. Entities reach the game through `IWorld` and `IEntityBody`. `SimulatedWorld`
  implements them without a game, and an s&box adapter is planned. Messages leave through `INetworkTransport`.

## Adding projects

Other areas, such as the analyzer, the addon scanner, DarkRP and the server generator, get a project when they have
code. There are no empty placeholders.
