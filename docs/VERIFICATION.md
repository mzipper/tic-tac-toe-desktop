# Verification record

Verified on Windows x64, 2026-11-15, with .NET SDK 10.0.404 and Avalonia 12.1.6.

## Automated

- Build: zero warnings and errors with nullable analysis and warnings as errors.
- 31 tests: all pass. Includes all 8 / 76 winning lines, an independently
  enumerated geometric oracle, invalid moves, immutable state, both draw cases,
  simultaneous wins, undo, and tactical cross-layer computer moves.
- Classic Hard: exhaustively explore every human reply as X and as O; no losses.
- Session tests: pending setup, reset confirmation, human-as-O opening, computer
  failures, undo during search, and stale replies after reset.
- `dotnet format --verify-no-changes`: passes.
- Locked development and runtime-specific dependency restores are kept separate.

## Actual desktop checks

- Run both the development app and the self-contained Windows executable.
- Classic and Four boards layouts; all four boards form one vertical column.
- Default 1220×890 and minimum 980×780 logical window sizes; the complete board
  stack and setup controls fit without scrolling. Marks scale with their squares.
- Player-facing copy omits geometric totals and implementation details. The
  mode is called Four boards, with four 4×4 boards in one game.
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
full accessibility validation remains future work.
