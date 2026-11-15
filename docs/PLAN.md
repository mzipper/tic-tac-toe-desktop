# Implementation plan

## Product

A free, offline desktop game built with C# and Avalonia. Windows is the first
supported and tested platform; preserve a practical path to macOS.

Required: classic 3×3 and four 4×4 boards in one game, stacked in one column,
local human versus human, human versus computer, new game, and accessible rules.

Confirmed with the owner: standard straight-line cube wins (including diagonals)
and local two-player. The four boards are parts of one match, not independent games.

## Delivery steps

1. Establish Git, reproducible .NET tooling, solution, style/analyzer settings.
2. Implement immutable game state, generated winning lines, legal moves, undo,
   and a cancellable computer opponent. Verify core rules and tactics.
3. Build an Avalonia MVVM interface: game setup, responsive boards, turn/result
   feedback, last-move/win highlights, undo, visual rules, and keyboard use.
4. Verify human/computer interaction, cancellation/reset behavior, resizing,
   keyboard focus, and actual Windows rendering; package a runnable Windows build.
5. Finish concise contributor/AI guidance and record decisions, commands,
   limitations, and follow-up work.

## First-version boundaries

Include: three computer difficulty levels, choice of human mark, local undo,
reset confirmation, and in-app rules with concrete cross-board examples.

Defer: network play, accounts, match persistence, sound, 3D rotation, installers,
store distribution, and Mac signing/testing. Avoid dependencies on paid tooling.

## Quality bar

- Rules have no UI dependency. UI remains responsive while the computer thinks.
- Dependency injection at the application boundary; interfaces for actual seams.
- SOLID applied proportionally: cohesive responsibilities and small contracts,
  without generic engines, unnecessary repositories, or speculative abstractions.
- Meaningful rules/AI/session tests, compiler/analyzer checks, and formatting.
- Clear status text and symbols; color is supplementary. Keyboard and mouse work.
- Player-facing text excludes implementation details and geometric totals.
- The four-board stack fits the window in a single column without scrolling.
- Documentation is short, linked, and kept consistent with implemented behavior.

## Delivery status

First version implemented. Rules and local two-player were confirmed with the
owner. Windows checks and the remaining platform limits are recorded in
`VERIFICATION.md`. Future candidates: save/resume, optional hints, alternate
viewing axes, and Mac packaging. These are not requirements of the first version.
