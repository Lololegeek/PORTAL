# Runtime design

## Engine choice

The runtime has to be managed, sandboxable and close to GLua. GLua is LuaJIT (Lua 5.1 with a few 5.2 features) plus
syntax extensions by Facepunch. No managed engine runs it as is.

Assessed in December 2026, by reading the source of both managed engines:

| | Lua-CSharp 0.5.8 | MoonSharp 2.0.0 | Native LuaJIT or Lua 5.1 |
| --- | --- | --- | --- |
| Managed | Yes | Yes | No |
| Language | Lua 5.2 | Lua 5.2, with its own extensions | Lua 5.1 |
| Last stable release | 2026 | October 2016; a 3.0 beta came out in July 2026 | Maintained |
| Instruction limit | Public hook, inherited by coroutines | `AutoYieldCounter` covers one coroutine, not those it creates nor nested calls | Count hook, which JIT-compiled code skips |
| Strings | Byte strings, as an option | UTF-16 text | Byte strings |
| License | MIT | BSD-style | MIT |

**Lua-CSharp** was chosen. The inherited hook makes the instruction limit hold in every coroutine, and byte strings
give the same results as Garry's Mod for `#"é"`, `string.sub` and binary data. Its main risk is its 0.x version: the
API can change. It is confined to `Portal.Runtime.Lua` for that reason.

A native engine would be faster and closer to GLua, but a bug in it would corrupt the host process.

### Corrections to the engine

Where Lua-CSharp 0.5.8 differs from Lua or LuaJIT, `Portal.Runtime.Lua` corrects it:

| Problem | Correction |
| --- | --- |
| After other statements, `f(...)`, `{...}` and `return ...` can pass leftover values as extra arguments | `OpenVarArgRepair` rewrites the compiled functions |
| `string.format` ignores C rules for `%g`, `%e`, `%x`, flags and rounding | Own implementation, `StringFormatter` |
| `tostring` and `table.concat` write up to 17 digits instead of 14 | `NumberText` |
| Fractions are refused as positions and counts, such as `string.sub(s, 1, 2.5)` | `IntegerArguments` drops them, as LuaJIT does |

Check each one when upgrading the engine. The tests that cover them are `VariableArgumentTests`, `StringFormatTests`,
`NumberTextTests` and `IntegerArgumentTests`.

## Life cycle

`LuaRuntimeFactory` creates an `ILuaRuntime`, which owns one Lua state.

| State | Meaning |
| --- | --- |
| `Ready` | Can load and execute scripts |
| `Executing` | Cannot be reset, disposed or re-entered |
| `Faulted` | A limit interrupted an execution part-way. `Reset` is required |
| `Disposed` | Final |

- `LoadScript` compiles. It throws `LuaExecutionException` on a syntax error.
- `ILuaScript.Execute` runs. It returns a `LuaExecutionResult` and does not throw for script errors.
- `ILuaScript.Unload` removes the hooks and timers the script registered, including those registered by its
  callbacks. Its global variables stay.
- `Reset` replaces the Lua state and reinstalls the libraries.

Scripts in one runtime share their globals, as addons do in Garry's Mod. Use one runtime per addon for isolation.

A runtime is synchronous and not thread-safe.

## Errors

`LuaExecutionResult.Error` is the error that stopped the execution. `NonFatalErrors` holds those that did not, such
as a failing timer. `LuaErrorKind` separates syntax, runtime, unsupported API, limit and sandbox errors.

Host functions throw `LuaExecutionException`. Lua sees a normal error with a position, and `pcall` can catch it.
Error objects such as tables cross host calls unchanged.

## Host objects

`ILuaExecutionContext.CreateUserData` wraps a C# object in a Lua userdata with a metatable. Lua code can only use it
through that metatable. `Vector` and `Angle` work this way, and entities are planned to.

## Host calls into Lua

Each callback runs on its own Lua thread. As a result, `coroutine.yield` cannot cross a host function such as
`hook.Run` and raises an error. In Garry's Mod, `hook.Run` is written in Lua, so a hook can yield there.
