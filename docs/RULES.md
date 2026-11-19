# Game rules

## Shared rules

Two marks, X and O, alternate. X always starts. Choose any empty legal cell.
Occupied or out-of-range positions do not consume a turn. A completed line wins
immediately; later moves are rejected. If the last available cell produces a
win, the win takes precedence over a draw. Otherwise a full position is a draw.
Highlight every winning line completed by the final move.

## Classic

One 3×3 board. Three matching marks in a row, column, or either diagonal win.
There are 8 lines and 9 cells.

## Four boards

Four 4×4 boards form one game. Display all four vertically, in order, without
scrolling:

```text
Board 1
Board 2
Board 3
Board 4
```

These are logical slices of a cube. Screen placement does not define winning
lines. There is no requirement to win individual boards and no forced next-board
rule. A player may select any empty cell on any layer.

Four matching marks win along any straight, continuous line in the cube:

- 40 lines lie within the four layers (10 per layer).
- 16 run through matching row/column positions on all four layers.
- 16 are diagonals in vertical row/column planes.
- 4 are space diagonals.

Total: **76 winning lines**. A line has four equally spaced coordinates. Each
coordinate changes by -1, 0, or +1 on each step, with at least one changing.
Arbitrary zigzags or bent paths do not count.

Developer notation: `L1 A1` means board 1, column A, row 1. The game labels its
boards plainly; detailed positions remain available in tooltips and accessible
labels. Examples:

| Type | Winning positions |
| --- | --- |
| Within one layer | L2 A3 → L2 B3 → L2 C3 → L2 D3 |
| Straight through layers | L1 B2 → L2 B2 → L3 B2 → L4 B2 |
| Vertical-plane diagonal | L1 A2 → L2 B2 → L3 C2 → L4 D2 |
| Space diagonal | L1 A1 → L2 B2 → L3 C3 → L4 D4 |

The internal geometry is a cube model; this is not the player-facing mode name.
Code uses zero-based `(Layer, Row, Column)` and flattens to
`((layer * size) + row) * size + column`. UI labels are one-based / A–D.

## Opponents, undo, reset

Opening the app shows mode previews, then pending settings under the New game
title. During an unfinished match with moves, New game first offers Start new
game or Keep Playing. Start new game opens mode previews with the active
choices preloaded; it does not end the match. Empty and finished matches skip
confirmation. No match starts until Start Game is selected, which starts it
immediately without another prompt. Back and browsing help preserve pending
choices. Keep Playing or Escape dismisses the upfront confirmation and returns
to the match. After Start new game is confirmed, setup has no close or Cancel
button and cannot return to that match. Escape goes from settings to mode
selection; at mode selection it does nothing. Help closes back to the setup page
it came from. Setup opened from an empty/finished match still supports dismissal.

Local play uses two people at one computer. Against the computer, the human
chooses X or O. Computer moves use the same legal-move rules as human moves.

Local undo removes one move. Computer undo removes the last human move and any
reply after it; while thinking, it cancels that reply. A computer opening alone
cannot be undone, since it would simply be played again. Undo reopens a finished
match. New Game confirmation and setup do not clear the current position or cancel
its computer turn. Keep Playing returns to that match before confirmation.
Play Again reuses the active match settings, even if pending choices differ.
Starting a match and undoing both cancel old search.

## Computer difficulty

- **Easy:** random legal move, with no tactical guarantees.
- **Medium:** immediate win, otherwise block an immediate threat, then a
  depth-limited search (up to 2 plies).
- **Hard / classic:** immediate tactics, then full minimax with alpha-beta
  pruning. Never loses against legal human replies.
- **Hard / cube:** immediate tactics, then iterative deepening (up to 5 plies),
  line-based evaluation and move ordering. It stops at approximately 650 ms or
  150,000 search checks; Medium's cube time budget is approximately 180 ms.

Time limits are cooperative checks, not real-time deadlines. Cube searches keep
the last completed depth and always retain a legal fallback. Hard cube play is
stronger search, not a solved or guaranteed-unbeatable opponent.
