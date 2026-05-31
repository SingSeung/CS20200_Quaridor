module Quoridor.Cli.Program

open System
open Quoridor.Game

// ---- Glyphs -----------------------------------------------------------------

let private dotChar    = "·"   // ·
let private hPlaced    = "---"
let private hSelect    = "═══"  // ═══
let private hGapPlace  = "-"
let private hGapSelect = "═"   // ═
let private vPlaced    = "|"
let private vSelect    = "║"   // ║

// ---- Small helpers ----------------------------------------------------------

let private playerName (p: Player) = match p with O -> "O" | X -> "X"
let private modeName  (m: Mode)    = match m with Movement -> "MOVEMENT" | Wall -> "WALL"

let private writeColored (color: ConsoleColor) (s: string) =
    let prev = Console.ForegroundColor
    Console.ForegroundColor <- color
    Console.Write(s : string)
    Console.ForegroundColor <- prev

let private writeLinePadded (width: int) (s: string) =
    if s.Length < width then
        Console.WriteLine(s + String.replicate (width - s.Length) " ")
    else
        Console.WriteLine(s)

// ---- Renderer ---------------------------------------------------------------

let private renderHeader () =
    let sb = System.Text.StringBuilder()
    sb.Append("   ") |> ignore
    for c in 1..9 do
        sb.Append(sprintf " %d " c) |> ignore
        if c < 9 then sb.Append(' ') |> ignore
    writeLinePadded 60 (sb.ToString())

let private renderCellRow (state: GameState) (r: int) =
    let cur = activePos state
    let validDests =
        if state.Mode = Movement then
            validDestinations state cur |> Set.ofList
        else Set.empty

    Console.Write(sprintf "%d  " r)
    for c in 1..9 do
        Console.Write(" ")
        let cell = (r, c)
        let color, ch =
            if cell = state.OPos then ConsoleColor.White, "O"
            elif cell = state.XPos then ConsoleColor.White, "X"
            elif state.Mode = Movement && cell = state.Ghost && state.Ghost <> cur then
                ConsoleColor.Yellow, playerName state.Turn
            elif validDests.Contains cell then
                ConsoleColor.DarkGray, dotChar
            else
                ConsoleColor.DarkGray, "."
        writeColored color ch
        Console.Write(" ")
        if c < 9 then
            let placedV =
                state.VWalls.Contains((r, c))
                || state.VWalls.Contains((r - 1, c))
            let isPreview =
                state.Mode = Wall
                && state.WallOrient = Vertical
                && (let (wr, wc) = state.WallCursor in
                    wc = c && (r = wr || r = wr + 1))
            if isPreview then
                let color =
                    if isWallPlacementValid state
                    then ConsoleColor.Green else ConsoleColor.Red
                writeColored color vSelect
            elif placedV then
                Console.Write(vPlaced)
            else
                Console.Write(" ")
    Console.WriteLine("     ")

let private renderSepRow (state: GameState) (r: int) =
    Console.Write("   ")
    for c in 1..9 do
        let placedH =
            state.HWalls.Contains((r, c))
            || state.HWalls.Contains((r, c - 1))
        let isPreview =
            state.Mode = Wall
            && state.WallOrient = Horizontal
            && (let (wr, wc) = state.WallCursor in
                wr = r && (c = wc || c = wc + 1))
        if isPreview then
            let color =
                if isWallPlacementValid state
                then ConsoleColor.Green else ConsoleColor.Red
            writeColored color hSelect
        elif placedH then
            Console.Write(hPlaced)
        else
            Console.Write("   ")
        if c < 9 then
            let placedGap = state.HWalls.Contains((r, c))
            let isPreviewGap =
                state.Mode = Wall
                && state.WallOrient = Horizontal
                && (let (wr, wc) = state.WallCursor in wr = r && wc = c)
            if isPreviewGap then
                let color =
                    if isWallPlacementValid state
                    then ConsoleColor.Green else ConsoleColor.Red
                writeColored color hGapSelect
            elif placedGap then
                Console.Write(hGapPlace)
            else
                Console.Write(" ")
    Console.WriteLine("     ")

let private renderFrame (state: GameState) (errMsg: string option) =
    Console.SetCursorPosition(0, 0)
    renderHeader ()
    for r in 1..9 do
        renderCellRow state r
        if r < 9 then renderSepRow state r

    writeLinePadded 80 ""
    writeLinePadded 80
        (sprintf "Player %s — %s mode    O walls: %d    X walls: %d"
            (playerName state.Turn) (modeName state.Mode)
            state.OWalls state.XWalls)
    let help =
        match state.Mode with
        | Movement -> "WASD: move ghost    ENTER: confirm    Q: wall mode    ESC: quit"
        | Wall     -> "WASD: cursor   SPACE: rotate   ENTER: place   Q: movement mode   ESC: quit"
    writeLinePadded 80 help
    writeLinePadded 80 ""
    match errMsg with
    | Some m ->
        let prev = Console.ForegroundColor
        Console.ForegroundColor <- ConsoleColor.Red
        writeLinePadded 80 m
        Console.ForegroundColor <- prev
    | None ->
        writeLinePadded 80 ""

// ---- Input handling ---------------------------------------------------------

type private StepResult =
    | Continue of GameState * string option
    | Quit
    | Win of GameState * Player

let private step (state: GameState) (key: ConsoleKeyInfo) : StepResult =
    let afterConfirm s' =
        match winner s' with
        | Some p -> Win (s', p)
        | None -> Continue (s', None)
    match state.Mode with
    | Movement ->
        match key.Key with
        | ConsoleKey.W -> Continue (moveGhost state (-1,  0), None)
        | ConsoleKey.S -> Continue (moveGhost state ( 1,  0), None)
        | ConsoleKey.A -> Continue (moveGhost state ( 0, -1), None)
        | ConsoleKey.D -> Continue (moveGhost state ( 0,  1), None)
        | ConsoleKey.Enter ->
            match applyMove state with
            | Some s' -> afterConfirm s'
            | None ->
                Continue (state,
                    Some "Invalid move: select a highlighted destination first.")
        | ConsoleKey.Q       -> Continue (enterWallMode state, None)
        | ConsoleKey.Escape  -> Quit
        | _                  -> Continue (state, None)
    | Wall ->
        match key.Key with
        | ConsoleKey.W        -> Continue (moveWallCursor state (-1,  0), None)
        | ConsoleKey.S        -> Continue (moveWallCursor state ( 1,  0), None)
        | ConsoleKey.A        -> Continue (moveWallCursor state ( 0, -1), None)
        | ConsoleKey.D        -> Continue (moveWallCursor state ( 0,  1), None)
        | ConsoleKey.Spacebar -> Continue (rotateWall state, None)
        | ConsoleKey.Enter ->
            match applyWall state with
            | Some s' -> afterConfirm s'
            | None ->
                Continue (state, Some "TERMINAL ERROR: Invalid Wall Placement")
        | ConsoleKey.Q       -> Continue (enterMovementMode state, None)
        | ConsoleKey.Escape  -> Quit
        | _                  -> Continue (state, None)

/// Overwrite the status / help area with a clearly visible game-over
/// banner. Sits at lines 18..22, which is exactly the band of lines
/// written by renderFrame after the 9×9 board (header + 9 cell rows + 8
/// separator rows = 18 lines).
let private renderGameOver (p: Player) =
    let blank = String.replicate 80 " "
    Console.ResetColor()
    Console.SetCursorPosition(0, 18)
    Console.WriteLine(blank)
    Console.ForegroundColor <- ConsoleColor.Yellow
    let banner = sprintf "  *** GAME OVER — Player %s wins! ***" (playerName p)
    Console.WriteLine(banner.PadRight(80))
    Console.ResetColor()
    Console.WriteLine("  Press any key to exit.".PadRight(80))
    Console.WriteLine(blank)
    Console.WriteLine(blank)

// ---- Console setup / teardown ----------------------------------------------

let private initConsole () =
    (try Console.OutputEncoding <- System.Text.Encoding.UTF8 with _ -> ())
    (try Console.CursorVisible <- false with _ -> ())
    Console.Clear()

let private cleanup () =
    (try Console.ResetColor() with _ -> ())
    (try Console.CursorVisible <- true with _ -> ())
    Console.WriteLine()

// ---- Main -------------------------------------------------------------------

[<EntryPoint>]
let main _argv =
    initConsole ()
    try
        let rec loop (state: GameState) (err: string option) =
            renderFrame state err
            let key = Console.ReadKey(true)
            match step state key with
            | Quit ->
                cleanup ()
                printfn "Goodbye."
                0
            | Win (finalState, p) ->
                renderFrame finalState None
                renderGameOver p
                Console.CursorVisible <- true
                Console.ReadKey(true) |> ignore
                Console.ResetColor()
                printfn ""
                0
            | Continue (s', e') ->
                loop s' e'
        loop initialState None
    with ex ->
        cleanup ()
        eprintfn "Error: %s" ex.Message
        1
