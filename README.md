# Tic Tac Toe

A free, offline C# / Avalonia desktop game. Play classic **3×3**, or
**four 4×4 boards in one game**, stacked in a single column. Both modes support local two-player
and computer opponents. Windows is the first tested platform.

## Run

Install the .NET SDK specified in `global.json` (10.0.404, with later 10.0.4xx
patches allowed). No paid IDE, Avalonia subscription, or online account is needed.

```powershell
dotnet restore TicTacToe.sln --locked-mode
dotnet run --project src/TicTacToe.Desktop
```

This workspace also has a local SDK under ignored `.tools/`. On Windows, the
wrapper finds that SDK first and otherwise uses the installed SDK:

```powershell
.\scripts\run.ps1
```

On another Windows machine without an SDK, `scripts/bootstrap.ps1` downloads the
pinned SDK into `.tools/dotnet` and verifies its SHA-512 checksum. Then run
`scripts/dotnet.ps1 restore TicTacToe.sln --locked-mode` and `scripts/run.ps1`.

For a portable Windows build, run `scripts/publish.ps1` and launch
`.artifacts/win-x64/TicTacToe.Desktop.exe`. This is the only file needed to share
the game: it includes its .NET runtime, dependencies, and license notices.
Native libraries extract automatically to the Windows temporary directory on launch.
Publishing uses clean staging and replaces the production folder only after
confirming it contains exactly one EXE; other folders under `.artifacts` are preserved.
After owner review, `scripts/archive-release.ps1` keeps the approved EXE in
`.artifacts/releases/<version>/TicTacToe.Desktop.exe`. One EXE is retained per
version; an existing, different EXE is never overwritten. Ordinary publishing
does not add release archives. These are local files, not remote publications.

## Play

- Choose **Classic** or **Four Boards** from the board previews, then choose your
  opponent and select **Start Game**. Computer games also offer difficulty and
  your mark. **Back** keeps your choices while you browse modes.
- Startup and **New game** share a titled setup flow: choose a game mode first,
  then choose game settings. During an unfinished match, **New game** first asks
  whether to **Start new game** or **Keep Playing**. After confirming, setup
  cannot return to the old match: Escape goes back from settings to modes and
  stays on the mode page. **Start Game** starts immediately, without another
  confirmation. X always starts; choose O to let the computer open.
- The turn message identifies the player and mark. Three pulsing dots indicate
  the computer's turn; Windows' animation preference is respected.
- Both modes center the boards, with the mode and match settings on the left and
  static player identities and turn information on the right.
- Click any empty square. In Four boards mode, you may play on **any** board.
- The last move has a stronger border. Winning cells have a green background and
  border, and the result is announced in text.
- **Undo turn** removes one local move, or your last turn and the computer reply.
- After a win or draw, **Play Again** immediately reuses the active settings;
  **Change Settings** opens the choices. The result and these actions appear
  together below Classic's board or beside Four Boards. The final board remains visible.
- **How to play** has Classic, Four boards, and Gameplay & controls tabs. Help
  initially opens on the active mode; browsing examples never changes your game
  or setup.
- **About** shows the build version and a **Licenses** tab with the complete
  third-party notices, available offline. Select a component to read its terms.
  Close or Escape returns to the game or setup.

| Key | Action |
| --- | --- |
| Tab / Shift+Tab | Navigate controls and board cells |
| Arrow keys | Move focus within a board |
| Page Up / Page Down | Focus the same position on the previous / next layer |
| Enter / Space | Activate the focused control or cell |
| Ctrl+N / Ctrl+Z | Open New Game settings / undo turn |
| F1 / Escape | Open help / close help or the confirmation; navigate back within confirmed setup |

Easy picks random legal moves. Medium wins/blocks immediately and searches short
tactics. Hard is unbeatable in classic mode. Four-layer Hard uses a bounded
search, **not perfect play**.

## Develop and verify

```powershell
dotnet build TicTacToe.sln --no-restore
dotnet test TicTacToe.sln --no-build --no-restore
dotnet format TicTacToe.sln --no-restore --verify-no-changes
```

Or use `scripts/verify.ps1` with the local SDK. The workspace sandbox needs
single-process MSBuild and an unsandboxed test runner (the test host uses local
sockets); this is an execution-environment restriction, not an app dependency.

Use VS Code's free Avalonia extension for a XAML layout preview. The actual app
can always be rebuilt and relaunched with `scripts/run.ps1`. No paid hot-reload
package is installed. See [development guidance](CONTRIBUTING.md).

## Repository map

| Location | Responsibility |
| --- | --- |
| `src/TicTacToe.Core` | Immutable state, legal moves, winning lines, computer search |
| `src/TicTacToe.Desktop` | Avalonia views, styles, MVVM presentation and match orchestration |
| `tests/TicTacToe.Tests` | Rules, exhaustive classic AI replies, tactics, session races |
| `docs/RULES.md` | Precise rules and coordinate examples |
| `docs/ARCHITECTURE.md` | Boundaries, SOLID, async safety, and design decisions |
| `docs/VERIFICATION.md` | Actual checks and remaining validation limits |
| `CHANGELOG.md` | Project-only release notes, reviewed by the owner before finalizing |
| `AGENTS.md` | Short entry point and invariants for AI contributors |
| `design-preview/index.html` | Local comparison of proposed new-game flows and layouts |

## Current scope

Includes three difficulties, choice of mark, last-move feedback, undo, keyboard play,
rules, reset confirmation, and highlighted wins. Matches and settings live only
in memory; closing the app discards them. No networking, accounts, telemetry,
sound, or 3D view. macOS builds remain untested and unbundled.

The language, SDK, framework, and testing libraries are free. Dependency license
information is in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). The source
project's own distribution license has not been selected by its owner.
