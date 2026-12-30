# Verification record

Verified on Windows x64 with .NET SDK 10.0.404 and Avalonia 12.1.6.
Latest automated checks and single-file Windows release: 2026-11-25. Earlier
gameplay flow checks and portable Windows builds are recorded below.

## macOS build path

- Added a local publish script that packages a self-contained Avalonia build as
  `TicTacToe.app` for `osx-arm64` or `osx-x64`, plus README setup instructions.
- Not validated: this Windows environment has no .NET SDK and cannot execute or
  visually inspect a macOS app. Runtime-specific macOS lock files must be
  generated on a Mac using the README restore command. Signing and notarization
  are not included.

## Release archive simplification (2026-11-25)

- Removed date/time folders. Checked that both `0.1.0` test EXEs and production
  had the same SHA-256, copied one verified EXE directly into
  `.artifacts/releases/0.1.0/`, then deleted only the two identical test folders.
  The existing copy remains a review build; its changelog is still a draft.
- Ordinary publishing no longer creates release archives. The separate
  `scripts/archive-release.ps1` command is for use after owner review and keeps
  one EXE per version. It reuses matching content and refuses a different build
  for an already archived version. Updated the release workflow documentation.
- Parsed both PowerShell scripts, checked the existing-copy and refusal paths,
  and verified the flat archive's hash, one-file layout, and original folder-build
  preservation. No C# or UI code changed, so game tests and visual checks were
  not repeated for this follow-up.

## Earlier version/archive checks (2026-11-25; timestamp layout superseded)

- Set the desktop project's explicit version to `0.1.0`; About continues to read
  assembly metadata. Added project-only `CHANGELOG.md` with a draft entry awaiting
  owner review, and documented the approval and version-bump workflow.
- `scripts/verify.ps1`: zero build warnings/errors, all 47 tests passed, and
  formatting verification passed outside the sandbox for local socket/pipe access.
- Published twice with locked dependencies. Both builds were archived separately
  under `.artifacts/releases/0.1.0/<UTC-build-timestamp>/`. SHA-256 checks proved
  the first archive was not modified and the newest copy matches production.
- Native EXE metadata and generated assembly metadata identify version `0.1.0`.
  Production contains exactly one EXE; the original 279-file folder archive is
  intact. The changelog is not copied into production or the EXE archive folders.
- Attempted to inspect About in the running release, but the desktop helper
  repeatedly returned `no monitor found for window` after refreshing the handle
  and activating the window. This follow-up's visual recheck could not be completed;
  no UI layout code changed. Earlier visual checks remain historical. macOS and
  real screen-reader use remain untested. License consolidation was deferred.

## License dialog simplification (2026-11-25)

- Follow-up: removed only the decorative X/O from About. Release publishing and
  `git diff --check` passed; visually inspected the rebuilt EXE's About tab at
  default 860×620 and minimum 760×500 client sizes. No tests were added or rerun
  for this presentation-only deletion. Other About text and license content are
  unchanged; macOS remains untested.
- Removed Copy all notices, its status message and clipboard handler, and its
  view-model payload. License contents remain selectable and read-only. Updated
  player documentation and retained the existing version-display test.
- Build: zero warnings/errors; all 47 tests passed; format verification passed.
  Tests and the formatter ran outside the sandbox for local socket/pipe access.
- Rebuilt production with `scripts/publish.ps1`; confirmed it still contains only
  the EXE. Visually checked its Licenses tab at default 860×620 and minimum
  760×500 client sizes: no copy button or reserved footer, and the notice pane
  uses the freed space. The original folder-build archive is unchanged.
- This follow-up changes only the About dialog. Earlier Classic/Four boards
  visual checks below still apply. macOS and real screen-reader use remain untested.

## Initial single-file release and About (2026-11-25)

- Locked development restore and `scripts/verify.ps1`: build with zero warnings
  or errors, all 47 tests passed, and formatting verification passed. The sandbox
  test host could not connect over local sockets; the successful run was outside
  the sandbox, as required by this environment. Two new regressions check embedded
  component copyrights/full license terms and the complete Copy all payload.
- Updated only Windows publishing locks for the SDK's single-file tooling;
  existing game dependency versions and development locks are unchanged.
- `scripts/publish.ps1` produced exactly one file, `TicTacToe.Desktop.exe`, in
  `.artifacts/win-x64`. Launched that self-contained EXE directly. Old loose DLLs,
  symbols, and notices were removed from production output after staging passed.
- Preserved the previous output unchanged in
  `.artifacts/previous-folder-build-20261125-114912`: 279 files, including the old
  EXE, 218 DLLs, and its original `ThirdPartyNotices` directory. Publishing leaves
  this sibling archive alone.
- Visually inspected Classic and Four boards in the running release at the
  1220×890 default and 980×780 minimum client sizes. The toolbar remains usable
  and all four boards remain visible. Inspected About/Licenses at its default
  860×620 and minimum 760×500 client sizes; license text wraps and scrolls.
- Verified Version 1.0.0 in About while the main title remains Tic Tac Toe; no
  creator credit or game license is invented. Read embedded .NET and Avalonia
  notices, changed components after scrolling (returns to the top), and observed
  successful Copy all notices feedback. Mouse Close restores focus to About and
  preserves a played move/turn and pending Four boards setup choices.
- Escape closing is implemented but was not separately verified with the native
  automation helper, which targets the owner window for keyboard input. No real
  screen-reader or macOS validation was performed.

## Automated

- Build: zero warnings and errors with nullable analysis and warnings as errors.
- 47 tests: all pass. Includes all 8 / 76 winning lines, an independently
  enumerated geometric oracle, invalid moves, immutable state, both draw cases,
  simultaneous wins, undo, and tactical cross-layer computer moves.
- Classic Hard: exhaustively explore every human reply as X and as O; no losses.
- Session tests: startup and pending setup, Back/help navigation, confirmation,
  replay using active settings, player/result labels, human-as-O opening,
  computer failures, undo during search, and stale replies after reset. Opening
  settings preserves an ongoing computer turn; cancel becomes available when
  the first match starts. Post-game undo behavior remains unchanged.
- `dotnet format --verify-no-changes`: passes.
- Locked development and runtime-specific dependency restores are kept separate.

## Updated flow: actual Windows desktop checks

- Ran the development app and isolated launchers using its actual Avalonia views.
- Opening mode cards show outlined board previews. Choosing a mode opens its
  settings; opponent icons, segmented choices, mark labels, and equal-height
  Back / Start Game buttons are visible. Changing opponents keeps the footer
  stationary and hides computer-only settings for another player.
- Classic and Four Boards layouts; all four boards form one vertical column.
- Classic's header matches the board's left and right edges. The goal is under
  the mode title. A 16px gap separates the goal from labeled Opponent and
  Difficulty values (difficulty appears only for computer matches). The last-move line
  precedes the turn and instruction so those sit immediately above the board.
  The existing wording is retained. The latest placement-only revision is checked
  in Classic's desktop layout only; no additional gameplay or preview tests.
- Default 1220×890 and minimum 980×780 logical window sizes; the complete board
  stack and setup controls fit without scrolling. Marks scale with their squares.
- Computer turns show the correct mark, player label, and three-dot indicator;
  the indicator disappears when the move finishes.
- Finished matches show a single result above Play Again / Change Settings:
  centered below Classic's board, or beneath the player information in Four
  Boards' side panel. The repeated explanatory sentence is removed. Replay
  clears the board using the same settings and hides the result group.
- Layout regression check in the running Avalonia views: instruction, last-move,
  and result areas retain their space. Board position and size stay identical
  across computer turns/replies, undo, win, draw, and replay. Checked at default
  and minimum sizes, including Four Boards wins/undo/replay. Primary and secondary
  buttons use centered content and the same border thickness; paired labels
  have matching top positions and text heights.
- New Game opens settings over the preserved board. Starting an unfinished game
  opens confirmation with Keep Playing focused and enabled. Keep Playing returns
  to the same position and restores board focus.
- F1 opens help for the active mode. Page Down moves focus between boards.
- Help redesign, 2026-11-16: How to play presents Classic, Four boards, and
  Gameplay & controls as top-level tabs. Classic rules sit above row, column,
  and diagonal diagrams, without a redundant subtitle. Four boards explains that
  any board is playable and offers four equal-sized, clearly labeled example
  choices beside the selected board stack; the selected choice has a pale-blue
  fill and blue edge, and selecting it updates the preview. A slim divider
  separates the choices from the preview without enclosing it in a dark panel.
  Each example contains all four boards, with the other boards empty for the
  within-board win. Winning marks use the game’s green outline and X marks.
  Gameplay & controls explains mouse and keyboard input, undo/reset/replay, board
  feedback, and computer difficulty in spaced label-and-definition rows. Keycap
  styling is limited to keyboard keys; mouse, difficulty, and post-game labels
  remain plain text. The 920×720 dialog remains the same size across tabs. The
  three tabs have distinct tab-shaped surfaces, with separate selected and hover
  states. A single light outline encloses the middle; the selected white tab joins
  the panel with no gap or border beneath it. All tabs use the same inner content
  spacing. The panel's bottom edge separates the footer, with room above the
  return button and no duplicate divider. Inspected all three tabs in the rebuilt
  Windows app at default and minimum window sizes, including hover, arrow-key tab
  navigation, a single keyboard focus outline, scrolling, and example selection.
  The title, tabs, panel outline, and return button stay visible while content
  scrolls. The active match and pending settings remain isolated by the
  existing help-selection view-model state; tests were not run for this
  presentation change.
- Help wording and spacing, 2026-11-17: Both modes label their examples "Ways
  to win." Classic introduces the diagrams with "These examples show winning
  lines across, down, and diagonally." Its diagonal caption reads "Three Xs along
  a diagonal." Four boards uses "Select a pattern to see an example" and labels
  the diagram "Winning line example." Its section
  retains the 24px gap above it. Rebuilt with zero warnings/errors and visually
  inspected both tabs in the running Windows app at default and minimum window
  sizes.
- Pre-commit checks, 2026-11-17: solution build passed with zero warnings/errors;
  all 39 tests passed; formatting verification and `git diff --check` passed.
  Tests and formatting were rerun outside the sandbox after its local socket/pipe
  restrictions prevented the tool hosts from connecting. The final Classic
  diagonal wording was visually checked at default and minimum window sizes.

- Toolbar cleanup, 2026-11-17: Removed the repeated app name below the native
  title bar. New game (text only) and Undo turn are grouped on the left; outlined
  How to play remains on the right. The toolbar keeps its 64px height. Scoped
  hover/pressed styling and a light disabled Undo surface preserve the rest of
  the app's button styles. Undo's tooltip explains the active local/computer
  behavior; New game and How to play retain their existing tooltips. Visually
  inspected the rebuilt Windows app in Classic and Four boards at default and
  supported minimum sizes, including all four boards remaining visible. Checked
  hover, keyboard focus, New game/help dialogs, computer Undo, and both opponent
  tooltip variants. Solution build passed with zero warnings/errors; all 39
  existing tests, formatting verification, and `git diff --check` passed. Gameplay
  headings and typography remain unchanged for a separate review. macOS and other
  DPI/text-scale configurations were not tested. Rebuilt the self-contained
  Windows executable with `scripts/publish.ps1`, including dependency notices.

- Centered gameplay layout, 2026-11-17: Implemented the agreed browser design in
  the native app. Both modes use the same left-aligned 32px heading and short goal,
  followed by a 32px gap and two label/value rows for opponent and difficulty.
  The boards are centered independently of the side information. Player identities
  remain on one static row; the larger turn message, instructions, and last move
  are grouped on the right. Classic's result/actions stay below its board; Four
  boards' result/actions wrap within the right panel. Board styling is retained.
  Inspected both modes at default and minimum Windows window sizes. Completed a
  Classic row win and a Four boards space-diagonal win at minimum size: the boards
  stayed stationary, all four boards remained visible, and result actions fit.
  Checked local turns, keyboard focus, F1/Escape help, result settings, Undo after
  a win, computer opening as X, thinking feedback, and computer Undo. The portable
  Release app was also launched and inspected, including its minimum-size computer
  turn label wrapping without clipping. The Debug solution build passed with zero
  warnings/errors; all 39 tests, formatting verification, and `git diff --check`
  passed. Rebuilt the self-contained Release executable with dependency notices
  using `scripts/publish.ps1`. macOS and other DPI/text-scale configurations remain
  untested.

- Setup titles and navigation, 2026-11-18: Startup and the New game popup now
  share a persistent New game title, with Choose a game mode and Game settings
  page headings. The selected mode is shown as a labeled setting. New game
  preloads the active choices and always opens mode selection; browsing, help,
  and canceling leave the active match intact. Added regressions for both active
  modes and checked that opening setup still permits a pending computer reply.
  Debug build passed with zero warnings/errors; all 41 tests, formatting, and
  `git diff --check` passed. Inspected startup mode selection and settings at
  default and minimum Windows sizes, and both popup pages at minimum size,
  including Four boards settings, help return, and Escape cancellation. All
  titles and setup actions fit without scrolling. Rebuilt the portable Release
  app with dependency notices. macOS and other DPI/text scales remain untested.

- Selected mode emphasis, 2026-11-18: Retained the 16px Mode: label and enlarged
  the selected mode to 22px semibold. Rebuilt Debug and portable Release, and
  visually checked the longer Four boards mode row and surrounding settings at
  the normal Windows window size. `git diff --check` passed.

- Upfront New game confirmation, 2026-11-18: New game now asks before entering
  setup for an unfinished match with moves. Continue opens mode selection;
  Start Game applies the draft directly. Removed the pending-settings summary
  from confirmation. Keep Playing and Escape preserve the match and restore
  focus. Debug build passed with zero warnings/errors; all 44 tests passed,
  including cancellation, in-flight replies during confirmation/setup, both
  active modes, empty/finished matches, and direct commit after setup. Tests and
  formatting ran outside the sandbox for the documented local host connection
  restriction. Inspected the running Windows app at its default size: upfront
  prompt, safe initial focus, Ctrl+N, Escape, Continue-to-mode focus, and direct
  Start Game clearing the board without another prompt. Minimum-size native
  resizing could not be verified through the available automation in this pass;
  macOS remains untested. Built a separate self-contained Release copy with
  notices at `.artifacts/confirm-first` to preserve the previously running app.
  Subsequently rebuilt the usual `.artifacts/win-x64` production folder with
  `scripts/publish.ps1`; publishing and notices completed successfully, and its
  desktop assembly matches the current Release build by SHA-256.
  The local browser prototype compares all three confirmation patterns, one/two
  setup pages, current/refined layouts, and optional opponent icons. Inspected
  its actual browser layout and exercised mode/settings selection, direct start,
  late confirmation, inline warning, empty/finished scenarios, and independent
  help returning to the unchanged draft. JavaScript syntax and diff checks pass.

- Confirmed setup navigation, 2026-11-18: Changed the upfront action to Start
  new game, removed separate Cancel buttons from the browser prototype, and
  disabled dismissal after confirming replacement. Confirmed setup hides its
  close button; Escape returns from settings to modes and stays on the mode
  page. Help still closes back to setup. The backing match remains isolated
  until Start Game replaces it. Debug build, all 45 tests, formatting, browser
  JavaScript syntax, and diff checks passed. Browser interactions verified Escape
  at both setup pages without resuming play. Native visual verification was
  interrupted by the user's physical Escape key; no native visual validation
  of this last behavior is claimed. Future desktop control requires the user's
  approval after explaining the planned actions. Rebuilt the usual
  `.artifacts/win-x64` self-contained Release output with notices and verified
  its desktop assembly against the latest Release build by SHA-256. Kept the
  running game open: loaded old EXE/DLL files were renamed and retained under
  `.artifacts/running-build-backup` while the new files were published. No
  desktop automation or game restart was performed during that rebuild.

## Earlier baseline checks

These checks predate the updated flow. The self-contained executable has since
been rebuilt; the checks below remain historical unless repeated above.

- Ran the prior self-contained Windows executable.
- Player-facing copy omits geometric totals and implementation details.
- How to play retains player rules, opponent choices, detailed undo/reset behavior,
  board feedback, and keyboard controls across three tabs. Examples show a win
  within one board first, matching positions second, and a diagonal across boards
  third, in separate numbered cards with dark grid outlines and larger blue Xs.
  Each example shows the complete four-board stack, including the empty boards
  in the within-board example; checked
  in the actual Windows app. The independent help selector lets players browse
  either mode; a session regression test ensures the match and pending setup stay intact.
- Mouse moves, computer response, status feedback, last-move feedback, and undo.
- Arrow-key focus movement, Page Down between layers, Ctrl+Z, F1/Escape,
  and Ctrl+N reset confirmation with safe initial focus and cancellation.
- Rules overlay blocks underlying input and returns focus when dismissed.
- Local cross-layer space-diagonal win: L1 A1, L2 B2, L3 C3, L4 D4. Correct
  winner text and four highlighted cells, with moves interleaved between players.

## Not established

macOS execution/signing, other Windows DPI/display configurations, screen-reader
behavior in a real assistive-technology session, store distribution, or online
play. Accessible control labels and live status annotations are implemented;
full accessibility validation remains future work. Windows animation preference
is read by the indicator; changing the OS preference was not tested.
