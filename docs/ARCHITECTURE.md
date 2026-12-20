# Architecture and decisions

## Boundaries

```mermaid
flowchart LR
    Views["Avalonia views / input"] --> VM["View models / match orchestration"]
    VM --> Core["Core: state and rules"]
    VM --> AI["IComputerOpponent"]
    Search["ComputerOpponent"] -. implements .-> AI
    Search --> Core
```

`Core` is an ordinary .NET class library with no Avalonia dependency. The desktop
project references it. Tests reference both projects, but run without starting an
Avalonia application. Framework-specific presentation could be replaced later;
replacing a UI would still require rebuilding that UI.

| Type / file | Responsibility |
| --- | --- |
| `GameDefinition` | Board dimensions, coordinate conversion, immutable line catalog |
| `GameState` | Immutable position/history, validation, win/draw detection, undo |
| `ComputerOpponent` | Off-thread move selection and bounded negamax search |
| `MainWindowViewModel` | Pending/active setup, commands, match lifecycle, async turn guards |
| `GameSetupViewModel`, `MatchSettings` | Draft choices, mode/settings navigation, immutable match configuration |
| `Views/GameSetupView` | Shared startup and popup presentation, native exclusive choices and view-only focus |
| `Views/BusyIndicator` | Three-dot activity animation and Windows reduced-animation preference |
| `Views/MatchContextView`, `Views/MatchStatusView`, `Views/MatchResultView` | Shared mode/settings heading, player/turn information, and result/action groups |
| `BoardViewModel`, `CellViewModel` | Display-ready cell state and accessible labels |
| `RulesExamplesViewModel` | Player-facing winning-line diagrams and example selection |
| `MainWindow.axaml` / `Styles.axaml` | Layout, dialogs, visual hierarchy, focus styling |
| `MainWindow.axaml.cs` | View-only sizing, keyboard routing, modal focus restoration |
| `App.axaml.cs` | Composition root and application lifetime |
| `Views/AboutWindow`, `AboutViewModel`, `Licensing/LicenseCatalog` | Modal version display and offline, selectable third-party notices |
| `build/ThirdPartyNotices.targets` | Embed notices from resolved packages and the self-contained runtime |

## State and concurrency

A move creates a new `GameState`, backed by immutable arrays. Invalid moves
return the original state with an explanatory error. UI code never edits cells
directly. Undo replays the retained history through the same legal-move API.

The computer receives a snapshot, difficulty, and cancellation token. Search
runs via `Task.Run`; UI updates resume on the caller's synchronization context.
Do not add `ConfigureAwait(false)` to view-model awaits that update UI state.

Reset/undo/close cancel the old turn and advance a revision. A reply is applied
only if its revision still matches, its token is not canceled, and the position
is still the exact snapshot that was searched. These guards handle even a
misbehaving opponent that ignores cancellation. Each turn owns/disposes its
cancellation source. Failures expose Retry, Undo, and New game instead of leaving
the interface permanently busy.

## SOLID in this project

- **Single responsibility:** state/rules, computer search, presentation, and
  platform input have distinct owners. Keep rule decisions out of click handlers.
- **Open/closed:** a different computer strategy can implement the existing
  contract. New board dimensions require explicit product/rules changes; there
  is intentionally no speculative generic rules framework.
- **Liskov substitution:** every opponent must return a legal move for a live
  position (or null for a finished one), without changing its snapshot. Cancellation
  uses the supplied token. Session guards still reject invalid/obsolete results.
- **Interface segregation:** one small asynchronous opponent contract; no broad
  service locator or all-purpose game service.
- **Dependency inversion:** the view model depends on `IComputerOpponent`;
  `App` chooses the implementation. Concrete immutable rule types remain direct
  dependencies because they are deterministic domain values, not infrastructure.

## Recorded choices

1. **C# / .NET 10 / Avalonia 12:** free tools, a 2D desktop fit, and a path to Mac.
   Windows is verified first. Dependencies and SDK are pinned; package locks are
   committed. Runtime-specific publishing uses a separate
   `packages.win-x64.lock.json`, so packaging cannot invalidate normal locked
   restores. No licensed Avalonia diagnostics/hot-reload package is required.
2. **Small MVVM implementation:** `INotifyPropertyChanged` and `ICommand` suffice.
   No DI container or MVVM framework is needed for the present scope.
3. **Generated geometry:** enumerate canonical straight-line directions and valid
   starts. Tests independently enumerate four-cell sets to verify the full cube
   catalog, rather than relying only on the generator to define its own oracle.
4. **64-bit computer search:** the cube fits in a `ulong`; each winning line is
   a bitmask. Alpha-beta and tactical ordering keep search bounded and responsive.
5. **Explicit setup application:** startup and New game both begin with mode
   previews, followed by pending opponent, difficulty, and mark choices. One setup
   view serves both, with a persistent New game title and a page heading. New game
   preloads the active choices but returns navigation to mode selection. Opening
   setup preserves the match and its search. For an unfinished match with moves,
   New game asks before entering setup; Start new game opens the mode page and Keep
   Playing dismisses the prompt. Start Game applies the draft immediately with
   no second confirmation. Once confirmed, a setup flag disables dismissal and
   hides its close button. Escape navigates to mode selection without resuming
   the old match; help returns to setup. Starting resets the flag. Empty/finished
   matches skip the prompt and still permit dismissal. Modal focus returns to
   the original control when the upfront prompt or unconfirmed setup is dismissed.
   Play Again uses active settings.
6. **Accessible 2D presentation:** coordinates, symbols, status text, a last-move
   border, and keyboard navigation supplement color. Both modes use a centered
   playing surface, with mode/settings on the left and players/turn on the right.
   Equal side columns keep the boards centered independently of the text. The
   shared 32px heading and goal sit above two ordinary label/value rows, separated
   by a 32px gap. Player identities stay on one static row; only the turn message
   indicates whose turn it is. Last-move text follows the turn instructions.
   Four boards form one vertical column. The native title bar identifies the app;
   the 64px command-only toolbar groups New game and Undo turn on the left and
   How to play and About on the right.
   Mode headings remain with the gameplay information below the toolbar.
   Toolbar commands stay available during play, and finished
   boards remain visible. The result and replay/settings actions form one group:
   centered beneath Classic's board, or beneath the players in Four Boards' side
   panel. One shared result view renders both groups. Board labels sit to
   the left of their squares. Resizable cells keep the complete stack visible at
   the supported minimum window size. Separate information columns and reserved
   result space keep the boards stationary across turns and results. Position
   details use tooltips/accessibility. Equal outer rows around the board keep
   Classic's result below it without shifting the board. Four boards' result
   buttons wrap within the right panel at the minimum window width.
7. **Player/developer information boundary:** the app calls the mode Four boards,
   gives plain-language instructions and visual examples, and omits geometric
   totals and implementation details. Exact geometry and search behavior remain
   documented here and in `RULES.md`.
8. **Independent help navigation:** a separate help-mode selection controls the
   examples. Opening help selects the draft mode from setup or active mode during play; browsing it never applies
   setup changes, resets the match, or starts a new game.

9. **Portable distribution and notices:** Windows publishing bundles the runtime
   and native dependencies into one EXE. Native libraries self-extract at startup.
   A clean staging directory is checked for exactly one EXE before replacing
   production output; sibling archives are untouched. License texts and package
   copyright metadata are embedded resources, collected from the resolved package
   versions at build time. About shows the assembly's informational version without
   its commit suffix; the main title remains Tic Tac Toe. Its Licenses tab reads
   resources without filesystem/network access. The owned modal and focus
   restoration are view concerns and do not alter the match or pending settings.
   New-game overlays expose the same dialog without dismissing setup. No creator
   credit or game-specific license is supplied.
10. **Explicit release identity:** the desktop project sets `<Version>` in one
    place. About reads the build metadata; the archive command reads the native EXE's
    product version (without its commit suffix) identifies a local release archive.
    Ordinary publishing updates only production. After owner review, the separate
    `archive-release.ps1` command retains one EXE per version without date/time
    folders. Identical archives are reused; a different build cannot overwrite an
    existing version. Project-only changelog entries remain drafts until the owner
    approves them; local archives do not imply approval or remote publication.

## Extension points and limits

Add save files using versioned plain data, separate from controls. Introduce a
storage interface only when persistence exists. A 3D view should consume the same
core coordinates, not redefine wins. Online multiplayer would require a separate
authoritative session/protocol design and is not supplied by the local view model.

The search is intentionally single-worker, has no transposition cache, and does
not solve cube play. The app currently has no persistent state, telemetry, or
network calls of its own. Cross-platform libraries alone do not establish Mac
compatibility: packaging, fonts, keyboard behavior, and signing still need testing.
