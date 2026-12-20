# AI contributor entry point

## Read first

1. `README.md`: game overview and run commands.
2. `docs/RULES.md`: exact game behavior; update it when rules change.
3. `docs/ARCHITECTURE.md` and `CONTRIBUTING.md`: boundaries, coding conventions, and repository map.
4. Relevant tests, then implementation. Treat current code/tests as evidence;
   flag inconsistencies with documentation instead of guessing.

## Invariants

- Use free C#/.NET and Avalonia tooling. No paid dependency or service requirement.
- Four 4×4 layers are ONE game. Include all 76 straight lines, including space
  diagonals. Any empty position on any layer is legal. X starts.
- Player-facing name: **Four boards**, each 4×4. Stack them in one column, fully
  visible without scrolling at the supported minimum size. Do not label this
  mode 4×4×4 in the UI. Core geometry and developer documentation may use that model.
- UI/help copy addresses players. Keep cell/line totals, search algorithms, and
  programmer information in developer docs. Help should use short visual examples.
- Removing technical information must preserve useful gameplay and control
  explanations. Give examples separate labeled panels and clearly outlined grids;
  avoid pale-gray-on-pale-gray diagrams.
- Every Four boards winning example shows all four boards. For a within-board
  win, show the winning marks on one board and leave the other three empty.
- Help has its own example-mode selector. Browsing either mode must not change
  the active match or pending new-game settings, or require starting a new game.
- Core remains UI-independent; states and histories are immutable.
- UI state changes occur on its owning context. Search runs off the UI thread.
- Cancel old computer turns on reset/undo/close. Late results cannot change a
  different state. Keep the revision and snapshot guards.
- Pending setup never silently resets an active match.
- Undo: one local move; against the computer, the last human turn and its reply.
- Classic Hard is perfect; cube search is bounded. Preserve this distinction.

## Commands

PowerShell with a local or installed SDK:

```powershell
.\scripts\dotnet.ps1 restore TicTacToe.sln --locked-mode
.\scripts\verify.ps1
.\scripts\run.ps1
.\scripts\publish.ps1
```

Run only meaningful checks for the change. UI changes require visual inspection
of the running app; a successful XAML compile is insufficient. Never claim Mac
validation from Windows. Keep docs concise and linked. Record actual checks and
remaining limitations in the handoff. No remote publication is implied.
