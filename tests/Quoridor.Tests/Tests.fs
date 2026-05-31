module Quoridor.Tests

open Xunit
open Quoridor.Game

// Helpers ---------------------------------------------------------------------

let private W = (-1,  0)
let private S = ( 1,  0)
let private A = ( 0, -1)
let private D = ( 0,  1)

// Initial state ---------------------------------------------------------------

[<Fact>]
let ``O starts at (9,5) and X at (1,5)`` () =
    Assert.Equal((9, 5), initialState.OPos)
    Assert.Equal((1, 5), initialState.XPos)

[<Fact>]
let ``each player starts with 10 walls`` () =
    Assert.Equal(10, initialState.OWalls)
    Assert.Equal(10, initialState.XWalls)

[<Fact>]
let ``O moves first`` () =
    Assert.Equal(O, initialState.Turn)

[<Fact>]
let ``initial mode is Movement and ghost is at active position`` () =
    Assert.Equal(Movement, initialState.Mode)
    Assert.Equal(initialState.OPos, initialState.Ghost)

// validDestinations -----------------------------------------------------------

[<Fact>]
let ``center cell on empty board has 4 valid destinations`` () =
    let s = { initialState with OPos = (5, 5); Ghost = (5, 5) }
    let dests = validDestinations s (5, 5)
    Assert.Equal<Set<int*int>>(
        Set.ofList [(4,5); (6,5); (5,4); (5,6)],
        Set.ofList dests)

[<Fact>]
let ``corner cell has 2 valid destinations`` () =
    let s = { initialState with OPos = (1, 1); Ghost = (1, 1); XPos = (9, 9) }
    let dests = validDestinations s (1, 1) |> Set.ofList
    Assert.Equal<Set<int*int>>(Set.ofList [(2,1); (1,2)], dests)

[<Fact>]
let ``opponent cell is not a valid destination`` () =
    let s = { initialState with OPos = (5, 5); XPos = (4, 5); Ghost = (5, 5) }
    let dests = validDestinations s (5, 5) |> Set.ofList
    Assert.DoesNotContain((4, 5), dests)

[<Fact>]
let ``jump destination is included when opponent is adjacent and beyond is clear`` () =
    let s = { initialState with OPos = (5, 5); XPos = (4, 5); Ghost = (5, 5) }
    let dests = validDestinations s (5, 5) |> Set.ofList
    Assert.Contains((3, 5), dests)

[<Fact>]
let ``W jumps over opponent when straight jump is valid`` () =
    let s = { initialState with OPos = (5, 5); XPos = (4, 5); Ghost = (5, 5) }
    let s' = moveGhost s W
    Assert.Equal((3, 5), s'.Ghost)

[<Fact>]
let ``side-step prefers left-perpendicular when jump is blocked`` () =
    // Opponent at (4,5), wall between (4,5) and (3,5) blocks the jump.
    // Left-perp of "up" is west, so the side-step lands at (4,4).
    let s = {
        initialState with
            OPos = (5, 5); XPos = (4, 5); Ghost = (5, 5)
            HWalls = Set.singleton (3, 5)
    }
    let s' = moveGhost s W
    Assert.Equal((4, 4), s'.Ghost)

[<Fact>]
let ``side-step falls back to right-perpendicular`` () =
    // Block jump and the left side-step; right side-step (4,6) remains.
    let s = {
        initialState with
            OPos = (5, 5); XPos = (4, 5); Ghost = (5, 5)
            HWalls = Set.singleton (3, 5)
            VWalls = Set.singleton (4, 4)
    }
    let s' = moveGhost s W
    Assert.Equal((4, 6), s'.Ghost)

[<Fact>]
let ``wall blocks a destination`` () =
    let s =
        { initialState with
            OPos = (5, 5); Ghost = (5, 5)
            HWalls = Set.singleton (4, 5) }
    let dests = validDestinations s (5, 5) |> Set.ofList
    Assert.DoesNotContain((4, 5), dests)

// moveGhost -------------------------------------------------------------------

[<Fact>]
let ``WASD moves the ghost to an adjacent valid destination`` () =
    let s = moveGhost initialState W   // (9,5) → (8,5)
    Assert.Equal((8, 5), s.Ghost)

[<Fact>]
let ``ghost is constrained to current pos and valid neighbours`` () =
    // From (9,5), pressing W reaches (8,5). Pressing W again would target
    // (7,5), which is two steps from current — must be rejected.
    let s1 = moveGhost initialState W
    let s2 = moveGhost s1 W
    Assert.Equal((8, 5), s2.Ghost)

[<Fact>]
let ``opposite direction returns ghost to current position`` () =
    let s1 = moveGhost initialState W   // ghost at (8,5)
    let s2 = moveGhost s1 S             // back to (9,5)
    Assert.Equal((9, 5), s2.Ghost)

[<Fact>]
let ``ghost cannot leave the board`` () =
    // O at (9,5) — pressing S would try (10,5), off the board.
    let s = moveGhost initialState S
    Assert.Equal((9, 5), s.Ghost)

// applyMove -------------------------------------------------------------------

[<Fact>]
let ``confirming with ghost at current pos is rejected`` () =
    Assert.Equal(None, applyMove initialState)

[<Fact>]
let ``confirming a valid ghost move flips the turn`` () =
    let s = moveGhost initialState W
    let s' = applyMove s |> Option.get
    Assert.Equal((8, 5), s'.OPos)
    Assert.Equal(X, s'.Turn)
    // Mode resets to Movement; ghost reset to new active player's position.
    Assert.Equal(Movement, s'.Mode)
    Assert.Equal(s'.XPos, s'.Ghost)

// Wall mode toggle ------------------------------------------------------------

[<Fact>]
let ``Q from movement enters wall mode`` () =
    let s = enterWallMode initialState
    Assert.Equal(Wall, s.Mode)

[<Fact>]
let ``Q from wall returns to movement and resets the ghost`` () =
    let s1 = enterWallMode initialState
    let s2 = moveWallCursor s1 D
    let s3 = enterMovementMode s2
    Assert.Equal(Movement, s3.Mode)
    Assert.Equal(s3.OPos, s3.Ghost)

[<Fact>]
let ``wall cursor is clamped to 1..8`` () =
    let s = enterWallMode initialState  // starts at (4,4)
    let s' = (s, [W; W; W; W; W]) ||> List.fold (fun st d -> moveWallCursor st d)
    Assert.Equal((1, 4), s'.WallCursor)

[<Fact>]
let ``SPACE toggles wall orientation`` () =
    let s0 = enterWallMode initialState
    Assert.Equal(Horizontal, s0.WallOrient)
    let s1 = rotateWall s0
    Assert.Equal(Vertical, s1.WallOrient)
    let s2 = rotateWall s1
    Assert.Equal(Horizontal, s2.WallOrient)

// Wall placement validity -----------------------------------------------------

[<Fact>]
let ``empty 4,5 horizontal wall is valid`` () =
    let s = { enterWallMode initialState with
                WallCursor = (4, 5); WallOrient = Horizontal }
    Assert.True(isWallPlacementValid s)

[<Fact>]
let ``out of range cursor would be invalid`` () =
    // Cursor can't actually leave [1..8] via moveWallCursor, but the
    // validator must defend against it anyway.
    let s = { enterWallMode initialState with WallCursor = (9, 9) }
    Assert.False(isWallPlacementValid s)

[<Fact>]
let ``placement with no walls left is invalid`` () =
    let s = { enterWallMode initialState with
                OWalls = 0
                WallCursor = (4, 5)
                WallOrient = Horizontal }
    Assert.False(isWallPlacementValid s)

[<Fact>]
let ``overlapping horizontal wall is invalid`` () =
    let s = { enterWallMode initialState with
                HWalls = Set.singleton (4, 5)
                WallCursor = (4, 6)
                WallOrient = Horizontal }
    Assert.False(isWallPlacementValid s)

[<Fact>]
let ``crossing horizontal and vertical at the same slot is invalid`` () =
    let s = { enterWallMode initialState with
                HWalls = Set.singleton (4, 5)
                WallCursor = (4, 5)
                WallOrient = Vertical }
    Assert.False(isWallPlacementValid s)

[<Fact>]
let ``placement that blocks a player's path is invalid`` () =
    let s = { enterWallMode initialState with
                HWalls = Set.ofList [(1,1); (1,3); (1,5); (1,7); (2,8)]
                XPos   = (2, 5)
                WallCursor = (1, 8)
                WallOrient = Vertical }
    Assert.False(isWallPlacementValid s)

// applyWall -------------------------------------------------------------------

[<Fact>]
let ``successful wall placement decrements count and flips turn`` () =
    let s = { enterWallMode initialState with
                WallCursor = (4, 5); WallOrient = Horizontal }
    let s' = applyWall s |> Option.get
    Assert.Equal(9, s'.OWalls)
    Assert.Equal(10, s'.XWalls)
    Assert.Equal(X, s'.Turn)
    Assert.Equal(Movement, s'.Mode)
    Assert.True(s'.HWalls.Contains((4, 5)))

[<Fact>]
let ``invalid wall placement returns None`` () =
    let s = { enterWallMode initialState with OWalls = 0 }
    Assert.Equal(None, applyWall s)

// Path existence (used by validity) -------------------------------------------

[<Fact>]
let ``pathExists on empty board is true for both players`` () =
    Assert.True(pathExists initialState O)
    Assert.True(pathExists initialState X)

[<Fact>]
let ``pathExists is false when a pawn is fully boxed in`` () =
    let s = { initialState with
                OPos   = (5, 5)
                HWalls = Set.ofList [(4, 4); (5, 4)]
                VWalls = Set.ofList [(5, 4); (4, 5)] }
    Assert.False(pathExists s O)

// Win condition ---------------------------------------------------------------

[<Fact>]
let ``O wins on reaching row 1`` () =
    let s = { initialState with OPos = (1, 5) }
    Assert.Equal(Some O, winner s)

[<Fact>]
let ``X wins on reaching row 9`` () =
    let s = { initialState with XPos = (9, 5) }
    Assert.Equal(Some X, winner s)

[<Fact>]
let ``no winner in initial state`` () =
    Assert.Equal(None, winner initialState)

[<Fact>]
let ``moving O into row 1 produces a winning state`` () =
    // O at (2,5), X moved away — pressing W then ENTER lands O on row 1.
    let s = { initialState with
                OPos = (2, 5); Ghost = (2, 5)
                XPos = (8, 7) }
    let g = moveGhost s W
    Assert.Equal((1, 5), g.Ghost)
    let f = applyMove g |> Option.get
    Assert.Equal((1, 5), f.OPos)
    Assert.Equal(Some O, winner f)

[<Fact>]
let ``moving X into row 9 produces a winning state`` () =
    // X at (8,5) on its turn, O moved away — pressing S then ENTER wins.
    let s = { initialState with
                Turn = X
                XPos = (8, 5); Ghost = (8, 5)
                OPos = (2, 3) }
    let g = moveGhost s S
    Assert.Equal((9, 5), g.Ghost)
    let f = applyMove g |> Option.get
    Assert.Equal((9, 5), f.XPos)
    Assert.Equal(Some X, winner f)
