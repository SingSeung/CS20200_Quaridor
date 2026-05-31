# CLI Quoridor — 2-Player Real-time Interaction

CS-20200 Programming Principles, Spring 2026 — Term Project.

A local two-player implementation of the board game *Quoridor*, written in F#
on .NET 10. The game runs in the terminal and uses real-time keyboard input:
WASD drives a *ghost piece* that previews a move; toggling into Wall mode
lets the player drive a wall cursor across grid intersections and place a
wall after confirming a green (valid) preview.

The full behavioural specification lives in
[`requirements.md`](requirements.md).

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (`dotnet --version`
  should report `10.x`).
- A terminal that supports ANSI colors and UTF-8 (Windows Terminal, modern
  PowerShell, macOS Terminal, most Linux terminals). A window at least
  **25 lines tall and 60 columns wide** is recommended.

No third-party packages need to be installed by hand — `dotnet build` will
restore everything in `*.fsproj`.

## Run the game

From the repository root:

```sh
dotnet run --project src/Quoridor.Cli
```

The first run will restore packages and build before launching. On
subsequent runs add `--no-build` for a faster start:

```sh
dotnet build
dotnet run --project src/Quoridor.Cli --no-build
```

## Controls

Both players share the same keyboard. The status line under the board shows
whose turn it is and which mode is active.

### Movement mode (default at the start of every turn)

| Key       | Action                                                       |
| --------- | ------------------------------------------------------------ |
| `W A S D` | Move the *ghost piece* one cell up / left / down / right.    |
| `ENTER`   | Confirm the move (ghost must be on a highlighted `·` cell). |
| `Q`       | Switch to **Wall mode**.                                     |
| `ESC`     | Quit the game.                                               |

The ghost is constrained: it can sit on your current cell, or on any of the
valid one-step destinations highlighted with `·`. Pressing a direction that
would leave that set is ignored.

### Wall mode

| Key       | Action                                                        |
| --------- | ------------------------------------------------------------- |
| `W A S D` | Move the *wall cursor* one intersection up / left / down / right. |
| `SPACE`   | Rotate the previewed wall (horizontal ⇄ vertical).            |
| `ENTER`   | Place the wall (only succeeds on a **green** preview).        |
| `Q`       | Switch back to **Movement mode** (does not consume the turn). |
| `ESC`     | Quit the game.                                                |

The wall preview is rendered **green** when valid and **red** when invalid
(out of bounds, overlapping a placed wall, no walls left, or it would
completely block either player's path to their goal row). Pressing `ENTER`
on a red preview prints `TERMINAL ERROR: Invalid Wall Placement` and keeps
you in Wall mode.

## Glyphs

| Glyph     | Meaning                                                       |
| --------- | ------------------------------------------------------------- |
| `O` / `X` | Player O's / Player X's pawn (current position).              |
| Yellow `O`/`X` | The ghost piece during your Movement mode.               |
| `·`       | A valid one-step destination from your current cell.          |
| `.`       | An empty cell.                                                |
| `---` / `\|`  | A placed horizontal / vertical wall.                      |
| `═══` / `║` (green) | Previewed wall — valid placement.                   |
| `═══` / `║` (red)   | Previewed wall — invalid placement.                 |

## Win condition

Player O wins by reaching any cell in row 1. Player X wins by reaching any
cell in row 9. The game prints the final board and `Player O wins!` (or
`Player X wins!`), waits for one keystroke, then exits.

## Project layout

```
quoridor/
├── README.md                # this file
├── requirements.md          # current behavioural spec (R1–R6)
├── Quoridor.slnx            # .NET solution
├── src/
│   ├── Quoridor.Core/       # pure game logic (types, BFS, validation)
│   │   └── Game.fs
│   └── Quoridor.Cli/        # real-time TUI: rendering & input loop
│       └── Program.fs
└── tests/
    └── Quoridor.Tests/      # xUnit tests for the core logic
        └── Tests.fs
```

## Tests

```sh
dotnet test
```

The test project (`Quoridor.Tests`) covers the pure functions in
`Quoridor.Core`: initial state, valid-destination computation, ghost
movement constraints, wall placement validation (overlap, no-walls-left,
path-blocking), mode toggles, and the win check. The TUI itself
(`Quoridor.Cli/Program.fs`) is verified by manual play in a real terminal,
since `Console.ReadKey` requires an interactive console.

## Use of Large Language Models


**What I used the LLM for.** I used Anthropic's Claude (via the Claude
Code CLI) to draft this project. I described the Quoridor rules and the
UI/UX I wanted — a real-time terminal interface where WASD drives a
ghost-piece preview, Q toggles into Wall mode, walls are previewed in
green / red, and ENTER confirms — and asked Claude to write a first-pass
F# implementation on .NET 10.

**What the LLM missed that I had to fix.** After playing the first build
I sent reprompts for each of the following:

- The ghost piece did not appear on screen — the first draft moved the
  pawn directly on each WASD press instead of showing a separate preview
  ghost.
- WASD needed to drive the ghost from one cell to another (ghost-to-ghost
  movement) rather than acting as a direct pawn command. I had to ask
  for the explicit ghost-piece cursor model.
- Reaching the goal row did not end the game cleanly. The winning state
  was computed, but the screen still showed the next player's status line
  under the board and the win text was easy to miss.
- Pawns could not jump over each other when adjacent. The first version
  treated the opponent's cell as simply unreachable, so I had to ask for
  Quoridor's standard jump and side-step rules to be reinstated.
