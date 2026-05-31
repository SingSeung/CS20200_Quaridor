namespace Quoridor

/// CLI Quoridor — real-time TUI variant. Pure functions over an
/// immutable GameState. The CLI layer owns IO, screen rendering, and
/// keyboard input.
module Game =

    type Player = O | X

    type Orientation = Horizontal | Vertical

    type Mode = Movement | Wall

    type GameState = {
        OPos: int * int
        XPos: int * int
        OWalls: int
        XWalls: int
        HWalls: Set<int * int>
        VWalls: Set<int * int>
        Turn: Player
        Mode: Mode
        Ghost: int * int          // movement-mode preview position
        WallCursor: int * int     // wall-mode cursor (intersection in 1..8 × 1..8)
        WallOrient: Orientation
    }

    let onBoard (r, c) = r >= 1 && r <= 9 && c >= 1 && c <= 9

    let activePos (s: GameState) =
        match s.Turn with O -> s.OPos | X -> s.XPos

    let opponentPos (s: GameState) =
        match s.Turn with O -> s.XPos | X -> s.OPos

    let initialState : GameState = {
        OPos = (9, 5)
        XPos = (1, 5)
        OWalls = 10
        XWalls = 10
        HWalls = Set.empty
        VWalls = Set.empty
        Turn = O
        Mode = Movement
        Ghost = (9, 5)
        WallCursor = (4, 4)
        WallOrient = Horizontal
    }

    /// True iff a placed wall blocks the edge between two orthogonally
    /// adjacent cells.
    let wallBetween (s: GameState) (r1, c1) (r2, c2) =
        if r1 = r2 then
            let leftCol = min c1 c2
            s.VWalls.Contains((r1, leftCol)) || s.VWalls.Contains((r1 - 1, leftCol))
        else
            let topRow = min r1 r2
            s.HWalls.Contains((topRow, c1)) || s.HWalls.Contains((topRow, c1 - 1))

    /// The destination the active player would reach by moving in the
    /// given direction from `cur`. Follows standard Quoridor rules:
    ///   - empty cell: step there
    ///   - opponent's cell + cell beyond is clear: jump over
    ///   - opponent's cell + jump blocked: side-step diagonally,
    ///     preferring left-perpendicular over right-perpendicular
    /// Returns None when no destination is reachable in this direction.
    let destinationInDir (s: GameState) (cur: int * int) (dr, dc) : (int * int) option =
        let opp = opponentPos s
        let dest1 = (fst cur + dr, snd cur + dc)
        if not (onBoard dest1) then None
        elif wallBetween s cur dest1 then None
        elif dest1 <> opp then Some dest1
        else
            let jump = (fst dest1 + dr, snd dest1 + dc)
            if onBoard jump && not (wallBetween s dest1 jump) then
                Some jump
            else
                let perpLeft, perpRight =
                    match dr, dc with
                    | -1, 0 -> (0, -1), (0,  1)   // facing up:    L=west,  R=east
                    | 1,  0 -> (0,  1), (0, -1)   // facing down:  L=east,  R=west
                    | 0, -1 -> (1,  0), (-1, 0)   // facing left:  L=south, R=north
                    | 0,  1 -> (-1, 0), (1,  0)   // facing right: L=north, R=south
                    | _     -> (0, 0), (0, 0)
                let leftCell  = (fst dest1 + fst perpLeft,  snd dest1 + snd perpLeft)
                let rightCell = (fst dest1 + fst perpRight, snd dest1 + snd perpRight)
                if onBoard leftCell && not (wallBetween s dest1 leftCell) then Some leftCell
                elif onBoard rightCell && not (wallBetween s dest1 rightCell) then Some rightCell
                else None

    /// Every cell the active player could legitimately move to in one
    /// turn from `fromCell`, including jump and side-step destinations.
    let validDestinations (s: GameState) (fromCell: int * int) =
        [(-1, 0); (1, 0); (0, -1); (0, 1)]
        |> List.choose (destinationInDir s fromCell)
        |> List.distinct

    let private goalRow player =
        match player with O -> 1 | X -> 9

    let private startOf (s: GameState) player =
        match player with O -> s.OPos | X -> s.XPos

    /// BFS over the cell graph (walls block edges; pawns are ignored for
    /// the reachability check used by R5.5-style path validation).
    let pathExists (s: GameState) player =
        let target = goalRow player
        let start = startOf s player
        let mutable visited = Set.singleton start
        let queue = System.Collections.Generic.Queue<int * int>()
        queue.Enqueue start
        let mutable found = false
        while not found && queue.Count > 0 do
            let (r, c) = queue.Dequeue()
            if r = target then found <- true
            else
                for (dr, dc) in [(-1, 0); (1, 0); (0, -1); (0, 1)] do
                    let nb = (r + dr, c + dc)
                    if onBoard nb && not (visited.Contains nb) && not (wallBetween s (r, c) nb) then
                        visited <- visited.Add nb
                        queue.Enqueue nb
        found

    let private flipTurn (s: GameState) : GameState =
        let nextTurn = match s.Turn with O -> X | X -> O
        let nextPos = match nextTurn with O -> s.OPos | X -> s.XPos
        { s with
            Turn = nextTurn
            Mode = Movement
            Ghost = nextPos }

    let private setActivePos (s: GameState) pos =
        match s.Turn with
        | O -> { s with OPos = pos }
        | X -> { s with XPos = pos }

    /// True iff the ghost is currently on a position the active player
    /// could legitimately move to.
    let canConfirmMove (s: GameState) =
        let cur = activePos s
        s.Ghost <> cur && (validDestinations s cur |> List.contains s.Ghost)

    /// Apply the confirmed move if valid. Returns Some newState (turn
    /// flipped) or None if the ghost is not on a valid destination.
    let applyMove (s: GameState) : GameState option =
        if canConfirmMove s then
            let dest = s.Ghost
            Some (flipTurn (setActivePos s dest))
        else
            None

    /// Drive the ghost piece by pressing a WASD direction. The ghost is
    /// placed on the destination the active player would reach by moving
    /// in that direction (per Quoridor jump/side-step rules). If no
    /// destination is reachable in that direction but the ghost is one
    /// simple step away in the opposite direction, the keystroke is
    /// treated as "undo" and the ghost returns to the current cell.
    let moveGhost (s: GameState) (dr, dc) : GameState =
        let cur = activePos s
        match destinationInDir s cur (dr, dc) with
        | Some d -> { s with Ghost = d }
        | None ->
            let ghostDelta = (fst s.Ghost - fst cur, snd s.Ghost - snd cur)
            let backDelta  = (-dr, -dc)
            if ghostDelta = backDelta then { s with Ghost = cur } else s

    /// Move the wall cursor across the 8x8 intersection grid, clamped
    /// to bounds.
    let moveWallCursor (s: GameState) (dr, dc) : GameState =
        let (r, c) = s.WallCursor
        let nr = max 1 (min 8 (r + dr))
        let nc = max 1 (min 8 (c + dc))
        { s with WallCursor = (nr, nc) }

    let rotateWall (s: GameState) : GameState =
        let next =
            match s.WallOrient with
            | Horizontal -> Vertical
            | Vertical -> Horizontal
        { s with WallOrient = next }

    /// Validate the wall at the current cursor + orientation. Reasons
    /// for invalidity include: out of range, no walls left, overlap, or
    /// path-blocking. Returns true iff placement would be accepted.
    let isWallPlacementValid (s: GameState) : bool =
        let (r, c) = s.WallCursor
        if not (r >= 1 && r <= 8 && c >= 1 && c <= 8) then false
        else
            let wallsLeft = match s.Turn with O -> s.OWalls | X -> s.XWalls
            if wallsLeft < 1 then false
            else
                let overlaps =
                    match s.WallOrient with
                    | Horizontal ->
                        s.HWalls.Contains((r, c - 1))
                        || s.HWalls.Contains((r, c))
                        || s.HWalls.Contains((r, c + 1))
                        || s.VWalls.Contains((r, c))
                    | Vertical ->
                        s.VWalls.Contains((r - 1, c))
                        || s.VWalls.Contains((r, c))
                        || s.VWalls.Contains((r + 1, c))
                        || s.HWalls.Contains((r, c))
                if overlaps then false
                else
                    let tentative =
                        match s.WallOrient with
                        | Horizontal -> { s with HWalls = s.HWalls.Add((r, c)) }
                        | Vertical -> { s with VWalls = s.VWalls.Add((r, c)) }
                    pathExists tentative O && pathExists tentative X

    /// Apply a confirmed wall placement if valid. Returns Some newState
    /// (wall added, count decremented, turn flipped, mode reset) or None.
    let applyWall (s: GameState) : GameState option =
        if not (isWallPlacementValid s) then None
        else
            let (r, c) = s.WallCursor
            let withWall =
                match s.WallOrient with
                | Horizontal -> { s with HWalls = s.HWalls.Add((r, c)) }
                | Vertical -> { s with VWalls = s.VWalls.Add((r, c)) }
            let decremented =
                match s.Turn with
                | O -> { withWall with OWalls = withWall.OWalls - 1 }
                | X -> { withWall with XWalls = withWall.XWalls - 1 }
            Some (flipTurn decremented)

    /// Switch to wall mode (Q from movement). Keeps the cursor and
    /// orientation from the previous wall-mode visit.
    let enterWallMode (s: GameState) : GameState =
        { s with Mode = Wall }

    /// Switch back to movement mode (Q from wall). Resets the ghost to
    /// the active player's position.
    let enterMovementMode (s: GameState) : GameState =
        { s with Mode = Movement; Ghost = activePos s }

    /// Winning player, if any. O wins by reaching row 1, X wins by
    /// reaching row 9.
    let winner (s: GameState) : Player option =
        if fst s.OPos = 1 then Some O
        elif fst s.XPos = 9 then Some X
        else None
