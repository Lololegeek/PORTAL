# PORTAL

[![CI](https://github.com/Lololegeek/PORTAL/actions/workflows/ci.yml/badge.svg)](https://github.com/Lololegeek/PORTAL/actions/workflows/ci.yml)

PORTAL aims to migrate Garry's Mod servers to s&box with as little manual work as possible: gamemodes, addons,
jobs, entities, maps, permissions and player data.

**It is an early prototype and cannot migrate a server yet.** Today it is a sandboxed, managed Lua runtime with
the first pieces of a Garry's Mod compatibility layer. That runtime is the base for everything else.

## What works today

| Area | State |
| --- | --- |
| Lua 5.2 runtime with instruction, time, allocation and output limits | Tested |
| Process isolation for untrusted scripts | Tested |
| `hook` library | Tested |
| `timer` library on a deterministic virtual clock | Tested |
| `SERVER`, `CLIENT`, `AddCSLuaFile`, `include`, `CurTime`, `FrameTime`, `IsValid` | Working, see [status](docs/compatibility/status.md) |
| GLua syntax (`!=`, `!`, `&&`, `\|\|`, `//`, `/* */`, `continue`, `DEFINE_BASECLASS`) | Tested |
| `Vector`, `Angle`, `Color` and custom metatables | Tested |
| `bit`, GMod's additions to `string`, `table` and `math`, helpers such as `istable` | Tested |
| `util.TableToJSON`, `util.JSONToTable`, the `file` library | Tested |
| Entities, players, teams and network variables, in a simulated world | Working, see [status](docs/compatibility/status.md) |
| Scripted entities, `NetworkVar`, gamemodes and the loading of a server directory | Tested |
| `net` library, between a server and simulated clients | Tested |
| Physics, firing weapons, console variables, `sql` | Not started: calls raise an explicit error |
| DarkRP 2.7.0 on a real server directory: it loads, spawns players and weapons, and reads the BSP entities | Working, see [DarkRP](docs/runtime/glua-compatibility.md#darkrp) |
| Analyzer, scanner, assets, s&box generation | Not started |

Real addons compile and many load, but traces, physics, body groups and drawing still raise explicit errors.

## Getting started

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```shell
git clone https://github.com/Lololegeek/PORTAL.git
cd PORTAL
dotnet build
dotnet test
dotnet run --project src/Portal.CLI -- runtime run samples/lua/hello.lua
```

The last command prints:

```
PORTAL runtime initialized
GMod hook compatibility works
Timer executed
```

## Commands

In the table, `portal` stands for `dotnet run --project src/Portal.CLI --`.

| Command | Purpose |
| --- | --- |
| `portal doctor` | Check that PORTAL works on this machine |
| `portal runtime info` | Show the Lua engine and the default limits |
| `portal runtime run <script.lua>` | Run a script in an isolated process |
| `portal runtime server <directory>` | Start the server of a `garrysmod` directory and report what fails |
| `portal runtime test <directory>` | Run every Lua file of a directory as a test |
| `portal compatibility list` | List the known Garry's Mod functions and their status |
| `portal compatibility inspect <api>` | Show the status of one function |

`runtime run` and `runtime test` run scripts as a server. Use `--realm client` for client code.

Files written by a script stay in memory and disappear with it. To keep them, choose a directory with
`runtime run --data-dir <directory>`.

Players can join after the script: `runtime run --player Alice --player Bob`. `--advance <seconds>` then lets timers run.
`--clients` also runs the code of each player's client and delivers the messages of the `net` library:

```shell
dotnet run --project src/Portal.CLI -- runtime run samples/network/shop.lua --clients --player Al --player Bo --advance 0.1
```

`runtime server` takes the same options, `--gamemode <name>` (`sandbox` by default) and `--script <file>` to run a script
once the server has started.

Every command accepts `--json`, `--verbose` and `--help`. Exit codes: `0` success, `1` the script or check failed,
`2` invalid usage, `3` stopped by the sandbox, `4` internal error.

`portal analyze`, `portal scan` and `portal migrate` are planned and do not exist yet.

## Documentation

- [Architecture](docs/architecture/overview.md)
- [Runtime design and engine choice](docs/runtime/design.md)
- [GLua compatibility](docs/runtime/glua-compatibility.md)
- [Sandbox security](docs/runtime/security.md)
- [API status](docs/compatibility/status.md)
- [Building](docs/development/building.md)
- [Contributing](CONTRIBUTING.md) and [reporting a vulnerability](SECURITY.md)

## License

PORTAL is licensed under the [GNU General Public License v3.0](LICENSE). If you distribute a modified version, you
must publish its source under the same license.

PORTAL is not affiliated with Facepunch Studios. Garry's Mod and s&box belong to their owners.
