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
| `goto` used as a name, such as `ulx.goto` | `glua_goto` |
| `DEFINE_BASECLASS(name)` | `local BaseClass = baseclass.Get(name)` |

Limits:

- In a `repeat` loop, `continue` is refused when the `until` condition uses a local variable of the body. The error
  says so.
- A variable cannot be named `continue`. Fields and Lua 5.2 labels can.
- As in LuaJIT, `goto` followed by a label name is a jump; anywhere else it is a name, renamed in the whole file.
  A name read from a string, such as `ulx["goto"]`, is not renamed.
- Syntax errors found by the engine quote the translated code, such as `near 'and'` for `&&`.

In December 2026, all 937 Lua files of the public [Garry's Mod](https://github.com/Facepunch/garrysmod) and
[DarkRP](https://github.com/FPtje/DarkRP) repositories compiled. Without the translation, 436 did. This covers the
syntax only: most of these files call functions that PORTAL does not provide.

## Language

- `setfenv`, `getfenv`, `module`, `package` and `loadstring` do not exist.
- `goto` is a keyword. LuaJIT also accepts it as a name.
- The `jit` library is missing. `debug` has only `getinfo` and `traceback`; `getinfo` drops `func` and `activelines`.
- `math.random` follows LuaJIT: its bounds keep their fraction, and it is seeded with `math.randomseed`.
- The `..` operator writes numbers with up to 17 digits, where Garry's Mod writes 14: `0.1 + 0.2 .. ""` gives
  `0.30000000000000004` instead of `0.3`. It is part of the engine. `tostring`, `print`, `string.format` and
  `table.concat` give the same text as Garry's Mod.
- The engine gives no line for a few errors, such as a nil table index. The message then starts with the file only.

## Realms

A runtime is either a server or a client. The host chooses with `GModEnvironmentOptions.Realm`, and the command line
with `--realm`. `SERVER` and `CLIENT` are `true` or `false` accordingly. `GAME_DLL` is only defined on the server and
`CLIENT_DLL` on the client. The menu state does not exist.

On the server, `AddCSLuaFile` finds the file like `include` does and adds it to `GModEnvironment.ClientFiles`. A file
that is missing or empty is reported as a non-fatal error. On the client, the function does nothing. Differences:

- Files are not sent. A client can include any file below its root, even one that the server did not add.
- Garry's Mod also sends some directories automatically, such as `lua/autorun/client`. They are not in the list.

## Types

`Vector` and `Angle` are userdata with 32-bit components, as in Garry's Mod. `Color` is a table with a metatable.
Differences:

- Writing an unknown component, such as `vector.speed = 1`, is an error.
- `FindMetaTable` returns `nil` for types that do not exist yet, such as `Weapon` and `Panel`. A script that extends
  them fails at that line.
- `ispanel` and `ismatrix` always return `false`.

## Utilities

Most additions to `string`, `table` and `math`, the color functions and the iterators were run next to the Lua files of
Garry's Mod on 87,608 generated calls, both on the PORTAL engine. All results were the same, except for the last digit
of `math.ease.OutBounce`. Functions that Garry's Mod writes in C++, such as those of `Vector`, `Angle` and `bit`, were
not part of it: they follow the wiki. Neither were those that return random results.

## JSON

The wiki does not describe the output of `util.TableToJSON` in detail. PORTAL follows the results quoted by the wiki and
by the [issues](https://github.com/Facepunch/garrysmod-issues) of Garry's Mod: numbers always have decimals (`5.0`),
vectors are `"[x y z]"`, angles are `"{p y r}"`, and an empty table is `[]`. `util.JSONToTable` turns such strings back
into vectors and angles, and keys that look like numbers or booleans into numbers or booleans. Differences:

- Members are written in the order of `pairs`, which is not the same as in Garry's Mod.
- Metamethods such as `__index` do not run.
- Both functions stop at 512 nested tables. `ignoreLimits` only removes the limit of 15,000 keys. Beyond that limit,
  keys are ignored without an error, as in Garry's Mod.

Not yet compared with a real server: how values that JSON cannot hold, such as functions, affect an array. PORTAL
skips them, and the array becomes an object with the remaining keys.

## Files

| Search path | Contents in PORTAL |
| --- | --- |
| `DATA` | The data directory: in memory, or the directory of `--data-dir` |
| `LUA`, `lsv`, `lcl` | The `.lua` files below the include root |
| `GAME`, `MOD`, `garrysmod` | Only `lua/` and `data/`. Maps, models, settings and gamemodes are not there. |
| `WORKSHOP`, `BSP`, `DOWNLOAD` and the other documented paths | An explicit compatibility error |
| Any other name, such as an addon title | Unknown path: `nil` or `false` |

Differences:

- `file.Write` accepts the extensions listed on the wiki. It refuses names with characters outside ASCII, names longer
  than 200 characters and names that Windows reserves, such as `con.txt`. It then returns `false`.
- `file.Write` returns `false` when the directory does not exist or the storage is full.
- `File` objects write to the disk on `Flush` and `Close` only. A file that a script never closes keeps the contents of
  the last `Flush`.
- The modes `r` and `rb`, `w` and `wb`, `a` and `ab` are the same: line endings are never changed.
- Reading past the end returns `nil`. Using a closed file, or writing to a file open for reading, is an error. The wiki
  does not describe these cases.
- On Linux, the names in a directory of the disk are case-sensitive when reading, as in Garry's Mod.

## Entities

Entities and players live in an `IWorld`. The default one, `SimulatedWorld`, has no game: entities keep the position,
model, color, health, owner and parent they are given, but nothing moves, collides or takes damage by itself. Functions
that need a game, such as `Entity:GetPhysicsObject` and `Player:GetEyeTrace`, raise a compatibility error.

As in Garry's Mod, index 0 is the map, the next ones are reserved for players, and an entity passed to `Remove` stays
valid until the next tick. The tick comes from the virtual clock: without `--advance` or `timer.Advance`, entities are
never removed. A removed entity is equal to `NULL`, and almost every method raises an error on it. Differences:

- `ents.Create` accepts any class, since a simulated world cannot know which ones exist.
- Weapons, vehicles and NPCs have the type `Entity`. `IsWeapon`, `IsVehicle` and `IsNPC` look at the prefix of the class.
- `ents.FindInSphere` and `ents.FindInBox` compare positions, as entities have no size.
- Attaching an entity to itself or to its descendants is an error.
- `CallOnRemove` functions run after the `EntityRemoved` hooks, in the order they were added. They are not in the
  `OnDieFunctions` field.
- Network variables are stored but not sent. The limits on their number and length do not apply.
- `Entity:GetNWString` and the similar functions return the default if the variable has another type.

## Scripted entities and weapons

Classes registered with `scripted_ents.Register` or `weapons.Register` inherit from their base as in Garry's Mod.
PORTAL calls `SetupDataTables`, `Initialize`, `Think`, `KeyValue`, `Use` and `OnRemove` on entities. The other functions
of `ENT` need a game and are never called. Weapons only receive `SetupDataTables`, `Initialize`, `KeyValue`, `Use` and
`OnRemove`: nothing can hold or fire them yet. Differences:

- `base_entity`, `base_anim`, `base_point`, `base_brush`, `base_filter`, `base_ai` and `weapon_base` always exist, with
  almost no behaviour. The files of a server replace them.
- `Initialize` only runs the first time an entity spawns.
- `OnRemove` runs after the `EntityRemoved` hooks and the `CallOnRemove` functions.
- The first `Think` runs one tick after `Spawn`. On the server, the next ones run every 0.2 seconds unless the function
  returns `true` after `NextThink`.
- `Entity:Use` raises a compatibility error on entities that are not scripted.
- A class that derives from itself is reported in the output instead of looping forever.
- Variables declared with `NetworkVar` are stored but not sent. Strings can be longer than 512 characters.

`SetupDataTables` runs before `OnEntityCreated` on the server and after it on the client, as the wiki describes. The
other points were not compared with a real server.

## Gamemodes

`portal runtime server <garrysmod directory>` loads a server. The host can do the same with `GModEnvironment.Game`.
`addons/*/gamemodes`, `addons/*/lua`, `gamemodes` and `lua` form one tree, in which addons come first. The order is:

1. The `base` gamemode, then `autorun/` and `autorun/server/` (or `autorun/client/`), in alphabetical order.
2. The `PreGamemodeLoaded` hook, the chosen gamemode and those it derives from, then `OnGamemodeLoaded`.
3. Weapons and entities: those of each gamemode, starting with `base`, then those of `lua/`.
4. `PostGamemodeLoaded`, `Initialize` and `InitPostEntity`. `Think` and `Tick` then run on every tick.

Differences:

- `lua/includes` and `lua/effects` are not loaded. PORTAL has its own version of the standard libraries.
- A server without a `base` gamemode gets a minimal one.
- A file that fails is reported and loading goes on. What the file did before the error remains, but an entity or
  weapon whose file fails is not registered.
- `duplicator.Allow` is not called for spawnable entities.
- The position of step 3 between the events was not compared with a real server.

### DarkRP

DarkRP 2.7.0 loads on a real server directory, with its `base` and `sandbox` gamemodes, from the command line:

```
dotnet run --project src/Portal.CLI -- runtime server <server>/garrysmod --gamemode darkrp --player Al --advance 5 --script probe.lua
```

With that run, `Al` joins as team 1 "Habitant" with 3500 money and the walk and run speeds of the job. The gamemode
spawns its six starting weapons, the map entities come from the BSP of the server, and the addons `darkrpmodification`
and `rive` load. `--clients` also runs the client side; it stops at the drawing functions, which raise an explicit
error (see below).

Still missing, each raising an explicit compatibility error:

- `util.PointContents` and `util.TraceLine`, which need the world geometry. DarkRP uses the first to place players and
  `rive` uses the second for its world checks.
- `Entity:GetSolid`, `Entity:GetInternalVariable` (the sky entities), `Entity:LookupSequence`, and
  `Entity:GetNumBodyGroups` (the body groups of a model).
- `Player:EnterVehicle`, and every drawing, panel and input function on the client (`surface`, `vgui`, `render`, `cam`,
  `derma`, `gui`, `input`, `mesh`, `CreateMaterial`).

The `rive` self test does not finish yet: its checks on NPCs, weapons and vehicles fail, and it stops at a missing
NPC that needs the traces above. It is not counted as passing.

### Nova City RP

A second DarkRP server with about twenty Workshop addons (ULib and ULX, FAdmin, ARC9, Glide and others) and its own
`novacity` addon was run the same way in December 2026. That run needed `ProtectedCall`, `gameevent.Listen`,
`sound.Add`, `game.AddAmmoType`, `Player:GetGravity`, `IMaterial:SetInt`, `Entity:WaterLevel`, `Entity:SetDSP`,
`engine.GetAddons` and `goto` as a name. With them, all 76 files of `novacity` load and its 46 jobs are registered.

It still fails:

- `Al` stays in team 1001 "Unassigned" without money, so DarkRP's `PlayerSelectSpawn` finds no job table. The cause
  is not found yet; a longer run does not change it.
- ULib reads the `PlayerAuthSpawn` hook, which Garry's Mod adds in `includes/extensions/player_auth.lua`. PORTAL does
  not load the `includes/extensions` files of the server yet.
- `glide_wheel` reads the `PhysObj` metatable, which does not exist without physics.
- `HTTP`, `util.Compress`, `Entity:GetSolid` and `Entity:GetInternalVariable` raise explicit compatibility errors.
- The Glide tool `glide_bullet_proof_tires` is missing from the server's files.

## Network messages

A script on the server and a script on a client only talk when a host connects their runtimes. `--clients` does it on the
command line: each player of `--player` gets a separate Lua state, which runs the same script, or the client side of the
same gamemode. What a client prints starts with the name of its player, such as `[Al]`.

`GModEnvironmentOptions.NetworkTransport` connects a runtime to anything else. Without it, and without `--clients`,
messages are lost, as if no player had finished loading.

Values use the sizes given by the wiki. `Vector`, `Angle` and normals use the compression of the Source engine, so they
lose the same precision: 1/32 of a unit for vectors and angles. Differences:

- Messages always arrive, in order, even unreliable ones. The 256 KB buffer of each player is not simulated.
- Messages arrive between two ticks, or at once while players connect. Ones sent by `timer.Advance` wait for the end
  of the script.
- `net.Write*` and the functions that send raise an error without `net.Start`.
- `net.Send` ignores the values of a table that are not connected players. Bots receive nothing.
- A client only knows the players and the entities it created itself. `net.ReadEntity` gives `NULL` for the other
  entities of the server. The health, team, position and network variables of players are not copied either.
- A client creates its players after it ran the script, or before `InitPostEntity` with a gamemode. Until then,
  `LocalPlayer()` is `NULL`.
- `net.SendPVS`, `net.SendPAS`, `RecipientFilter` and the matrix functions are missing.

Not compared with a real server: whether message names ignore case in `net.Start` (they do in PORTAL), errors about
missing messages, and the precision of angles.

## Players

`player.CreateNextBot` adds a bot. The host adds other players with `GModEnvironment.Players.Connect`, and the command
line with `--player`. They join after the script, with the Steam accounts `STEAM_0:1:0`, `STEAM_0:0:1` and so on.

A connection runs `PlayerConnect`, `OnEntityCreated`, `PlayerAuthed` (not for bots), `PlayerInitialSpawn` and
`PlayerSpawn`. The host calls `hook.Call`, so a script that replaces it receives these events. A hook that fails is
reported and the connection goes on. Differences:

- Without a gamemode, `PlayerSpawn` gives no weapons or model, and death changes no score.
- `PlayerAuthed` runs before `PlayerInitialSpawn`. The wiki does not give the order.
- `Player:Kill` does not call `DoPlayerDeath`, and the player counts as both the weapon and the killer.
- Messages go to the script output, after the name of the player.
- User groups are not read from `settings/users.txt`.

## Hooks

`hook.Call` follows Garry's Mod: the first hook that returns a non-nil first value ends the event, and up to six
values are returned. Otherwise the gamemode function runs. Differences:

- Hooks run in the order they were added. Garry's Mod iterates with `pairs`, which has no defined order.
- A hook added during an event first runs at the next event.
- `hook.GetTable` returns a copy.
- `hook.Run` reads the `GAMEMODE` global on every call.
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
