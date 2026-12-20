# Contributing

## Before you start

Open an issue for anything larger than a fix, so that the approach can be agreed on first. The project has no
license yet; contributions from other people can only be merged once it has one.

See [building](docs/development/building.md) for the setup.

## Code

- One main responsibility per file, with a name that says what it is.
- Public members have XML documentation. The build fails without it, and on any warning.
- No empty method, swallowed exception or stub that pretends to work. An unsupported Garry's Mod function raises a
  compatibility error.
- Commands in `Portal.CLI` parse input and print results. Logic belongs in the libraries.
- `Portal.Runtime.Lua` is the only project that may reference the Lua engine. No project references s&box yet.

## Tests

Every feature has tests, and every bug fix starts with a test that fails without it.

When you implement or change a Garry's Mod function:

1. Update its entry in `compatibility/gmod-api/catalog.json`.
2. Update the table in `docs/compatibility/status.md`.
3. Document differences from Garry's Mod in the entry's notes.

Tests check that the catalog, the table and the runtime agree. Use the `referenceCompatible` status only after
comparing the behaviour with a real Garry's Mod server, and say in the pull request how you did it.

Do not copy code from Garry's Mod or from addons. Describe the behaviour and write your own implementation.

## Commits

Use [Conventional Commits](https://www.conventionalcommits.org) in English, such as
`feat(timers): add deterministic timer scheduler`. One commit is one coherent change that builds and passes the
tests. Before pushing:

```shell
dotnet build -c Release
dotnet test -c Release --no-build
dotnet format --verify-no-changes
```
