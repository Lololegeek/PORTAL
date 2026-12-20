# Security policy

PORTAL runs scripts that may be hostile, so sandbox escapes are the most important reports.

## Reporting a vulnerability

Do not open a public issue. Use
[private vulnerability reporting](https://github.com/Lololegeek/PORTAL/security/advisories/new) and include the
script, the command and what it achieved.

Examples of vulnerabilities:

- A script reads or writes a file, starts a process, uses the network or reads an environment variable.
- `include` reads a file outside its root.
- A script affects another runtime, or survives `portal runtime run`.

A script that is stopped with a "limit exceeded" or "sandbox terminated" error is the expected behaviour.

## Supported versions

Only the latest commit of `main` is supported. The known limits of the sandbox are listed in
[docs/runtime/security.md](docs/runtime/security.md). Read them before running untrusted code.
