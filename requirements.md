# CLI Quoridor — 2-Player Real-time Interaction

**Course:** CS-20200 Programming Principles (Spring 2026)
**Project Title:** CLI Quoridor — 2-Player Real-time Interaction

## Overview

This project is a 2-player local multiplayer version of the board game
*Quoridor*. Two human players share a single terminal and take turns. Unlike a
line-based command interface, this variant uses a dynamic terminal UI: players
use real-time keyboard inputs (WASD, SPACE, ENTER) to control a *Ghost piece*
that previews a move, and to preview wall placements before confirming.

Throughout this document, board cells are addressed by `(row, col)` with
`row` and `col` in `1..9`. Row 1 is the top row, row 9 is the bottom row.

## Requirements

### R1. Player and Board Setup

R1.1. The program prints a 9×9 board to the terminal.

R1.2. Player O's pawn starts at `(9, 5)` (center of the bottom row). Player
O's goal is to reach any cell in row 1.

R1.3. Player X's pawn starts at `(1, 5)` (center of the top row). Player X's
goal is to reach any cell in row 9.

R1.4. Each player starts with 10 walls.

R1.5. Player O takes the first turn. Players alternate turns thereafter.

### R2. Display

R2.1. After every keystroke the program redraws the current board state.

R2.2. Each cell shows one of: `O` (Player O), `X` (Player X), `·` (a valid
destination during the active player's Movement mode), or `.` (empty).

R2.3. Placed walls render as `---` (horizontal) and `|` (vertical). The wall
currently being previewed during Wall mode renders in a thicker style
(`═══` and `║`) and is color-highlighted.

R2.4. The display shows row numbers `1`–`9` down the left edge and column
numbers `1`–`9` across the top edge.

R2.5. Below the board the display shows the current player, the current mode
(`MOVEMENT` or `WALL`), both players' remaining wall counts, and a one-line
controls help. When the most recent action was rejected, an error message
appears below the help line.

### R3. Movement Mode

R3.1. At the start of each turn the active player begins in Movement mode
with a *Ghost piece* positioned on the active player's current cell. The
valid destinations from the current cell are highlighted with `·`.

R3.2. The destination reachable in a given direction from the active
player's cell is computed as follows (standard Quoridor pawn-movement
rules):

  R3.2.1. **Simple step.** If the adjacent cell in that direction is on
  the board, not separated by a wall, and not occupied by the opponent,
  that cell is the destination.

  R3.2.2. **Straight jump.** If the adjacent cell holds the opponent and
  the cell two steps further in the same direction is on the board with
  no wall between the opponent's cell and that cell, the destination is
  that further cell.

  R3.2.3. **Side-step.** If the adjacent cell holds the opponent but the
  straight jump is blocked (off the board or by a wall), the destination
  is the diagonal cell adjacent to the opponent and perpendicular to the
  direction. The program prefers the left-perpendicular cell, falling
  back to the right-perpendicular cell if the left one is off the board
  or blocked by a wall from the opponent's cell. If neither is reachable,
  the direction has no destination.

R3.3. The keys `W`, `A`, `S`, `D` move the Ghost in the direction
indicated by R3.2 (up, left, down, right). If the destination in that
direction is None, the Ghost does not move — except as a quality-of-life
affordance: if the Ghost is currently one simple step away in the
*opposite* direction, the keystroke returns the Ghost to the active
player's current cell.

R3.4. `ENTER` confirms the move: the active pawn jumps to the Ghost's cell
and the turn ends. If the Ghost is still on the active player's current cell
(no destination chosen) the program prints
`Invalid move: select a highlighted destination first.` and stays on the
same turn.

R3.5. `Q` switches to Wall mode (R4) without consuming the turn.

R3.6. `ESC` quits the game immediately and prints `Goodbye.` before exiting.

### R4. Wall Mode

R4.1. Wall mode shows a *wall cursor* on the 8×8 grid of intersections
between cells. The cursor has an orientation: `Horizontal` (default on first
entry) or `Vertical`.

R4.2. A horizontal wall at intersection `(r, c)` sits between rows `r` and
`r+1`, spanning columns `c` and `c+1`. It blocks vertical movement between
cell `(r, c)`–`(r+1, c)` and between `(r, c+1)`–`(r+1, c+1)`.

R4.3. A vertical wall at intersection `(r, c)` sits between columns `c` and
`c+1`, spanning rows `r` and `r+1`. It blocks horizontal movement between
cell `(r, c)`–`(r, c+1)` and between `(r+1, c)`–`(r+1, c+1)`.

R4.4. The keys `W`, `A`, `S`, `D` move the wall cursor one intersection up,
left, down, or right respectively. The cursor is clamped to `1..8 × 1..8`.

R4.5. `SPACE` toggles the orientation between Horizontal and Vertical.

R4.6. The previewed wall is rendered **green** when the placement is valid
and **red** when the placement is invalid. A placement is invalid if any of
the following hold:

  R4.6.1. The active player has zero walls remaining.

  R4.6.2. The previewed wall overlaps an existing wall. Specifically:
    - Two horizontal walls overlap if their slots share at least one column
      position: a new horizontal wall at `(r, c)` is rejected if a horizontal
      wall already exists at `(r, c-1)`, `(r, c)`, or `(r, c+1)`.
    - Two vertical walls overlap if their slots share at least one row
      position: a new vertical wall at `(r, c)` is rejected if a vertical
      wall already exists at `(r-1, c)`, `(r, c)`, or `(r+1, c)`.
    - A horizontal wall and a vertical wall at the same slot `(r, c)` cross
      each other and may not coexist.

  R4.6.3. The previewed wall completely blocks either player's path to that
  player's goal row. After tentatively placing the wall, both Player O and
  Player X must still have at least one path of unblocked moves to their
  goal row.

R4.7. `ENTER` on a green preview places the wall, decrements the active
player's wall count by 1, and ends the turn.

R4.8. `ENTER` on a red preview prints
`TERMINAL ERROR: Invalid Wall Placement` and keeps the player in Wall mode
to try again. No state changes.

R4.9. `Q` switches back to Movement mode without consuming the turn. The
Ghost is reset to the active player's current cell.

R4.10. `ESC` quits the game immediately and prints `Goodbye.` before
exiting.

### R5. Turn Order

R5.1. Players alternate turns starting with Player O.

R5.2. A turn ends only when the active player issues a confirmed move
(R3.4) or a successful wall placement (R4.7). Mode switches (R3.5, R4.9),
ghost or cursor movements, orientation toggles, and rejected confirmations
do not consume the turn.

### R6. Win Condition and Game End

R6.1. The game ends as soon as a player's pawn enters their goal row
(row 1 for Player O, row 9 for Player X). The program prints the final
board, then prints `Player O wins!` or `Player X wins!` accordingly, waits
for any keystroke, and exits with status code 0.

R6.2. Because R4.6.3 guarantees both players always retain a path to their
goal, the game cannot deadlock.

R6.3. `ESC` ends the game without declaring a winner.

## Example Interaction

The program clears the terminal and draws the 9×9 grid with `X` at `(1, 5)`,
`O` at `(9, 5)`, and `·` dots at the four valid destinations from `(9, 5)`:
`(8, 5)`, `(9, 4)`, and `(9, 6)`. The status line reads
`Player O — MOVEMENT mode    O walls: 10    X walls: 10`.

Player O presses `W`. The Ghost moves to `(8, 5)`, shown as a yellow `O`
overlay; `(9, 5)` keeps its white `O`. Player O presses `ENTER`: the pawn
moves to `(8, 5)` and the turn passes to Player X.

Player X presses `Q` to switch to Wall mode. The wall cursor appears at
intersection `(4, 4)` in Horizontal orientation, drawn as a green `═══`
preview between rows 4–5 over columns 4–5. Player X presses `D` to move
the cursor to `(4, 5)`, then `ENTER`. The wall is placed, X's wall count
drops to 9, and the turn returns to Player O.

After many turns Player O's pawn reaches row 1. The program prints the
final board followed by `Player O wins!` and waits for a keystroke before
exiting.
