# Development guidelines

Read `README.md`, then the relevant sections of `docs/RULES.md` and
`docs/ARCHITECTURE.md`. Keep changes focused and documentation consistent with
the implementation. Do not introduce paid requirements.

## C# conventions

- Use the SDK in `global.json`, nullable reference types, implicit usings, and
  file-scoped namespaces. `.editorconfig` is the formatting source of truth.
- PascalCase for types/public members; camelCase for parameters/locals;
  `_camelCase` for private instance fields; interfaces start with `I`.
- Prefer explicit access modifiers, braces, descriptive names, and small methods.
- Use records/value types for coordinates and small immutable data. Avoid public
  mutable game state. Validate externally supplied values at the boundary.
- Name asynchronous operations with `Async`, propagate cancellation, and await
  tasks. `async void` is reserved for framework-required event signatures.
- Catch exceptions where recovery is possible. Keep diagnostic details in trace
  output and show a useful action to the player. Avoid silently swallowing errors.
- Comments explain intent, constraints, or non-obvious algorithms. Avoid narrating
  straightforward syntax or adding documentation boilerplate to every property.

## Architecture and SOLID

The core cannot reference Avalonia. Views and their event handlers contain only
presentation, focus, sizing, and keyboard behavior. A view model coordinates a
match; the rules remain in the core. Inject external behavior at the composition
root in `App.axaml.cs`. Use small interfaces at genuine replacement/test seams
(`IComputerOpponent`), rather than creating an interface for every class.

Prefer composition. Add abstraction when it removes duplication or isolates a
real dependency. Do not build a generic game engine, dependency-injection
container, networking layer, or interchangeable renderer for anticipated needs.

## Validation

1. Restore pinned dependencies with `--locked-mode`.
2. Run `scripts/verify.ps1` (build, tests, format verification).
3. For UI changes, run the actual app and inspect classic and four-layer modes
   at the default and minimum window sizes. Check keyboard focus and dialogs.
4. For rule/AI changes, add a behavior-focused regression test. For asynchronous
   changes, verify cancellation, late results, and error recovery.

Classic Hard must remain unbeaten against all human replies as either mark.
Cube Hard must never be described as perfect. Never introduce timing assertions
that depend on a particular machine's speed.

## Dependency updates

Use stable free packages. Update versions and both `packages.lock.json` and
`packages.win-x64.lock.json` together. For a deliberate update, restore the
solution and then the desktop project with `'-p:RuntimeIdentifier=win-x64'
--force-evaluate` (the MSBuild property selects its separate publishing lock).
Inspect changes and run verification. Refresh dependency notices when
changing shipped packages. Never commit `.tools`, `.artifacts`, build output,
credentials, or local IDE files.

## Commit messages

Use a short imperative description of the behavior changed. Include validation
and any remaining limitations in a PR description. Publishing and remote Git
setup are separate decisions; this repository starts locally.
