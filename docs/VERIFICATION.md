# Verification record

Verified on Windows x64 with .NET SDK 10.0.404 and Avalonia 12.1.6.
Full automated and flow checks: 2026-11-15. Latest Classic layout and development /
portable Windows builds: 2026-11-16.

## Automated

- Build: zero warnings and errors with nullable analysis and warnings as errors.
- 39 tests: all pass. Includes all 8 / 76 winning lines, an independently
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
- F1 opens help for the active mode. Page Down moves focus between boards. The
  Four Boards winning examples still show all four boards in each panel at the
  minimum size; help redesign and changes to undo were deferred.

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
