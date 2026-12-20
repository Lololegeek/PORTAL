# Sandbox security

Imported scripts are untrusted. Two layers contain them.

## Layer 1: inside the runtime

- **Allowlist.** Only reviewed library members exist. `io`, `package`, `load`, `dofile`,
  `collectgarbage`, `string.dump` and most of `os` are absent. `debug` keeps only `getinfo` and `traceback`. A test compares the whole global environment with the
  reviewed list, so an engine upgrade cannot add a function silently.
- **Denied platform.** The engine's file system, standard streams, environment variables and exit function are
  replaced by versions that refuse every call, in case a library escapes the allowlist.
- **Limits.** Instructions, time, allocated bytes and output are checked every 100 Lua instructions, in every
  coroutine. `pcall` cannot catch a violation.
- **Simulated clients.** With `--clients`, the server and the clients have separate Lua states. They also share one
  instruction limit and one time limit, so that they cannot send each other messages forever.
- **Recursion.** Runaway recursion raises a Lua error before it can overflow the process stack.
- **Reading files.** `include` and the `LUA` search path only show the `.lua` files under one root, which is the
  directory of the script unless `--include-root` says otherwise. For `runtime server`, it is the `lua` and `gamemodes`
  directories of the server and of its addons. Absolute paths, `..` escapes, links and alternate
  data streams are refused.
- **Writing files.** The `file` library keeps files in memory. With `--data-dir`, it changes that directory and nothing
  else. Scripts can also read, replace and delete what is already there, so do not choose a directory with other uses.
  Names must have one of the harmless extensions Garry's Mod allows, and Windows device names are refused.
- **Storage limit.** A script can add 64 MB in memory or 256 MB on the disk. Each file or directory also counts for
  4 KB, so that empty ones are limited too.

This layer alone is not enough. Limits are checked between instructions, so one long engine call escapes them. For
example, `string.find` with a hostile pattern can run for hours inside a single call.

## Layer 2: a separate process

`portal runtime run` and `portal runtime test` start one worker process per script.

- The parent kills the worker when the time limit plus a 5 second grace period has passed.
- The .NET runtime caps the managed heap (`--max-memory`, 512 MB by default).
- A crash ends the worker, not PORTAL.
- The worker only inherits the environment variables .NET needs to start.

`--in-process` skips this layer. Use it only for scripts you trust.

## What is not covered

- **The worker has the rights of the user who runs it.** Scripts have no function to reach the network or
  other files, but a bug in the engine or in .NET that gave them arbitrary code execution would not be contained.
  For hostile code, run PORTAL in a container or a virtual machine, under an account with few rights.
- The heap limit does not count native memory.
- The processor is not throttled. A script can use one core until its time runs out.
- On a crash of the parent process, a blocked worker can keep running.
- Scripts in the same runtime are not isolated from each other.
- Timing is visible to scripts through `SysTime` and `os.clock`.
