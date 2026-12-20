# Sandbox security

Imported scripts are untrusted. Two layers contain them.

## Layer 1: inside the runtime

- **Allowlist.** Only reviewed library members exist. `io`, `debug`, `package`, `require`, `load`, `dofile`,
  `collectgarbage`, `string.dump` and most of `os` are absent. A test compares the whole global environment with the
  reviewed list, so an engine upgrade cannot add a function silently.
- **Denied platform.** The engine's file system, standard streams, environment variables and exit function are
  replaced by versions that refuse every call, in case a library escapes the allowlist.
- **Limits.** Instructions, time, allocated bytes and output are checked every 100 Lua instructions, in every
  coroutine. `pcall` cannot catch a violation.
- **Recursion.** Runaway recursion raises a Lua error before it can overflow the process stack.
- **Includes.** `include` only reads `.lua` files under one root. It refuses absolute paths, `..` escapes, links and
  alternate data streams.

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

- **The worker has the rights of the user who runs it.** Scripts have no function to reach files or the network, but a
  bug in the engine or in .NET that gave them arbitrary code execution would not be contained. For hostile code, run
  PORTAL in a container or a virtual machine, under an account with few rights.
- The heap limit does not count native memory.
- The processor is not throttled. A script can use one core until its time runs out.
- On a crash of the parent process, a blocked worker can keep running.
- Scripts in the same runtime are not isolated from each other.
- Timing is visible to scripts through `SysTime` and `os.clock`.
