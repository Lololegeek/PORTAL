# GLua compatibility

PORTAL runs GLua on a Lua 5.2 engine. This page lists the differences with Garry's Mod. The status of each function
is in the [API table](../compatibility/status.md).

## Syntax

`Portal.GMod.Syntax` translates the GLua extensions to standard Lua before compilation. Line numbers do not change,
so errors point to the original source.

| GLua | Translation |
| --- | --- |
| `a != b` | `a ~= b` |
| `!a` | `not a` |
| `a && b`, `a \|\| b` | `a and b`, `a or b` |
| `// comment`, `/* comment */` | Removed |
| `continue` | `goto` to the end of the loop body |

Limits:

- In a `repeat` loop, `continue` is refused when the `until` condition uses a local variable of the body. The error
  says so.
- A variable cannot be named `continue`. Fields and Lua 5.2 labels can.
- Syntax errors found by the engine quote the translated code, such as `near 'and'` for `&&`.

In December 2026, all 937 Lua files of the public [Garry's Mod](https://github.com/Facepunch/garrysmod) and
[DarkRP](https://github.com/FPtje/DarkRP) repositories compiled. Without the translation, 436 did. This covers the
syntax only: most of these files call functions that PORTAL does not provide.

## Language

- `setfenv`, `getfenv`, `module` and `loadstring` do not exist.
- `goto` is a keyword. LuaJIT also accepts it as a name.
- The `jit` and `debug` libraries are missing.
- The `..` operator writes numbers with up to 17 digits, where Garry's Mod writes 14: `0.1 + 0.2 .. ""` gives
  `0.30000000000000004` instead of `0.3`. It is part of the engine. `tostring`, `print`, `string.format` and
  `table.concat` give the same text as Garry's Mod.

## Realms

A runtime is either a server or a client. The host chooses with `GModEnvironmentOptions.Realm`, and the command line
with `--realm`. `SERVER` and `CLIENT` are `true` or `false` accordingly. `GAME_DLL` is only defined on the server and
`CLIENT_DLL` on the client. The menu state does not exist.

On the server, `AddCSLuaFile` finds the file like `include` does and adds it to `GModEnvironment.ClientFiles`. A file
that is missing or empty is reported as a non-fatal error. On the client, the function does nothing. Differences:

- Nothing is sent, as there is no network yet. A client runtime can include any file below its root, even one that
  the server did not add.
- Garry's Mod also sends some directories automatically, such as `lua/autorun/client`. They are not in the list.

## Types

`Vector` and `Angle` are userdata with 32-bit components, as in Garry's Mod. `Color` is a table with a metatable.
Differences:

- Writing an unknown component, such as `vector.speed = 1`, is an error.
- `FindMetaTable` returns `nil` for types that do not exist yet, such as `Entity` and `Player`. A script that extends
  them fails at that line.
- `isentity`, `ispanel` and `ismatrix` always return `false`.

## Utilities

Most additions to `string`, `table` and `math`, the color functions and the iterators were run next to the Lua files of
Garry's Mod on 87,608 generated calls, both on the PORTAL engine. All results were the same, except for the last digit
of `math.ease.OutBounce`. Functions that Garry's Mod writes in C++, such as those of `Vector`, `Angle` and `bit`, were
not part of it: they follow the wiki. Neither were those that return random results.

## Hooks

`hook.Call` follows Garry's Mod: the first hook that returns a non-nil first value ends the event, and up to six
values are returned. Otherwise the gamemode function runs. Differences:

- Hooks run in the order they were added. Garry's Mod iterates with `pairs`, which has no defined order.
- A hook added during an event first runs at the next event.
- `hook.GetTable` returns a copy.
- `hook.Run` reads the `GAMEMODE` global on every call, since `gmod.GetGamemode` does not exist yet.
- Bad arguments to `hook.Add` and `hook.Remove` are reported as non-fatal errors, as in Garry's Mod.

## Timers

Timers run on a virtual clock. It moves when the host calls `TimerScheduler.Advance`, with `--advance` on the command
line, or with `timer.Advance` in a script. `timer.Advance` is a PORTAL extension for tests and does not exist in
Garry's Mod.

- Timers due at the same time run in the order they were scheduled.
- The shortest delay is one tick, 15 ms by default. A delay of 0 runs after one tick.
- `timer.Remove` takes effect immediately. Garry's Mod removes the timer on the next frame.
- A timer whose callback fails is reported and removed.

Not yet compared with a real server: what `timer.RepsLeft` and `timer.Exists` return during the last execution, and
the removal of failing timers.

## Sources

Behaviour was taken from the [Garry's Mod wiki](https://wiki.facepunch.com/gmod/) and by observing the public
[Lua sources](https://github.com/Facepunch/garrysmod). No code was copied. Nothing has been verified on a real server
yet, which is why no function has the "reference compatible" status.
