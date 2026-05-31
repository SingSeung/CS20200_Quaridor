"""Generate the Quoridor proposal PDF (CS-20200 term project)."""

from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import cm
from reportlab.lib.enums import TA_LEFT, TA_CENTER, TA_JUSTIFY
from reportlab.platypus import (
    SimpleDocTemplate, Paragraph, Spacer, PageBreak, KeepTogether
)


OUT_PATH = "proposal.pdf"


def build_styles():
    base = getSampleStyleSheet()
    styles = {
        "title": ParagraphStyle(
            name="title",
            parent=base["Title"],
            fontName="Times-Bold",
            fontSize=20,
            leading=24,
            alignment=TA_CENTER,
            spaceAfter=4,
        ),
        "subtitle": ParagraphStyle(
            name="subtitle",
            parent=base["Normal"],
            fontName="Times-Italic",
            fontSize=12,
            leading=14,
            alignment=TA_CENTER,
            spaceAfter=18,
        ),
        "h1": ParagraphStyle(
            name="h1",
            parent=base["Heading1"],
            fontName="Times-Bold",
            fontSize=14,
            leading=18,
            spaceBefore=14,
            spaceAfter=6,
            textColor="#222222",
        ),
        "h2": ParagraphStyle(
            name="h2",
            parent=base["Heading2"],
            fontName="Times-Bold",
            fontSize=12,
            leading=15,
            spaceBefore=10,
            spaceAfter=4,
            textColor="#222222",
        ),
        "body": ParagraphStyle(
            name="body",
            parent=base["BodyText"],
            fontName="Times-Roman",
            fontSize=11,
            leading=15,
            alignment=TA_JUSTIFY,
            spaceAfter=6,
        ),
        "req": ParagraphStyle(
            name="req",
            parent=base["BodyText"],
            fontName="Times-Roman",
            fontSize=11,
            leading=15,
            alignment=TA_JUSTIFY,
            spaceAfter=4,
            leftIndent=18,
        ),
        "subreq": ParagraphStyle(
            name="subreq",
            parent=base["BodyText"],
            fontName="Times-Roman",
            fontSize=11,
            leading=15,
            alignment=TA_JUSTIFY,
            spaceAfter=4,
            leftIndent=42,
        ),
        "code": ParagraphStyle(
            name="code",
            parent=base["BodyText"],
            fontName="Courier",
            fontSize=10,
            leading=13,
            alignment=TA_LEFT,
            spaceAfter=6,
            leftIndent=18,
        ),
        "info": ParagraphStyle(
            name="info",
            parent=base["Normal"],
            fontName="Times-Roman",
            fontSize=11,
            leading=14,
            alignment=TA_CENTER,
            spaceAfter=2,
        ),
    }
    return styles


def H1(text, s):
    return Paragraph(text, s["h1"])


def H2(text, s):
    return Paragraph(text, s["h2"])


def P(text, s):
    return Paragraph(text, s["body"])


def R(text, s):
    return Paragraph(text, s["req"])


def SR(text, s):
    return Paragraph(text, s["subreq"])


def C(text, s):
    return Paragraph(text, s["code"])


def build_story(s):
    story = []

    # Title block
    story.append(Paragraph("CLI Quoridor", s["title"]))
    story.append(Paragraph(
        "Term Project Proposal &mdash; Requirements Document", s["subtitle"]
    ))
    story.append(Paragraph("CS-20200 Programming Principles, Spring 2026", s["info"]))
    story.append(Paragraph("Proposal Due: May 4, 2026", s["info"]))
    story.append(Spacer(1, 0.6 * cm))

    # Overview
    story.append(H1("1. Overview", s))
    story.append(P(
        "This project is a command-line two-player local Quoridor game "
        "implemented in F# on .NET 10. Two human players share the same "
        "terminal and take turns. The board is a 9&times;9 grid. "
        "Player&nbsp;1 (<b>P1</b>, displayed as <font face='Courier'>1</font>) "
        "starts at the bottom edge and tries to reach the top edge. "
        "Player&nbsp;2 (<b>P2</b>, displayed as <font face='Courier'>2</font>) "
        "starts at the top edge and tries to reach the bottom edge. On each "
        "turn the active player either moves their pawn one square or places "
        "a wall that blocks pawn movement. The first player whose pawn "
        "reaches the opposite edge wins.",
        s,
    ))
    story.append(P(
        "Throughout this document, board cells are addressed by "
        "<i>(row, col)</i> with row and col in the range 1&ndash;9. "
        "Row&nbsp;1 is the top row and row&nbsp;9 is the bottom row, as "
        "printed in the terminal.",
        s,
    ))

    # R1
    story.append(H1("2. Requirements", s))
    story.append(H2("R1. Board and Initial State", s))
    story.append(R("R1.1. When the game starts, the program prints a 9&times;9 board to the terminal.", s))
    story.append(R("R1.2. P1's pawn starts at <i>(9,&nbsp;5)</i> (bottom-middle). P1's goal is to reach any cell in row&nbsp;1.", s))
    story.append(R("R1.3. P2's pawn starts at <i>(1,&nbsp;5)</i> (top-middle). P2's goal is to reach any cell in row&nbsp;9.", s))
    story.append(R("R1.4. Each player starts with exactly 10 walls.", s))
    story.append(R("R1.5. P1 makes the first move.", s))

    # R2
    story.append(H2("R2. Display", s))
    story.append(R("R2.1. After every successful action, the program prints the current board.", s))
    story.append(R(
        "R2.2. The display shows each cell. P1's pawn is shown as "
        "<font face='Courier'>1</font>, P2's pawn is shown as "
        "<font face='Courier'>2</font>, and an empty cell is shown as "
        "<font face='Courier'>.</font>.",
        s,
    ))
    story.append(R(
        "R2.3. The display shows placed walls between cells. Horizontal "
        "walls are shown as <font face='Courier'>===</font> between two "
        "rows. Vertical walls are shown as <font face='Courier'>|</font> "
        "between two columns.",
        s,
    ))
    story.append(R("R2.4. The display shows row numbers 1&ndash;9 down the left edge and column numbers 1&ndash;9 across the top edge.", s))
    story.append(R(
        "R2.5. Below the board, the display shows: which player's turn it "
        "is (<font face='Courier'>P1</font> or <font face='Courier'>P2</font>), "
        "the number of walls remaining for each player, and a prompt asking "
        "for input.",
        s,
    ))

    # R3
    story.append(H2("R3. Input Format", s))
    story.append(R(
        "R3.1. On each turn, the active player enters one command on a "
        "single line. Whitespace separates tokens. Input is "
        "case-insensitive.",
        s,
    ))
    story.append(R(
        "R3.2. A move command has the form <font face='Courier'>M &lt;D&gt;</font> "
        "where <font face='Courier'>&lt;D&gt;</font> is one of "
        "<font face='Courier'>U</font>, <font face='Courier'>D</font>, "
        "<font face='Courier'>L</font>, <font face='Courier'>R</font> "
        "(up, down, left, right). Example: <font face='Courier'>M U</font>.",
        s,
    ))
    story.append(R(
        "R3.3. A wall command has the form "
        "<font face='Courier'>W &lt;O&gt; &lt;r&gt; &lt;c&gt;</font> where "
        "<font face='Courier'>&lt;O&gt;</font> is "
        "<font face='Courier'>H</font> (horizontal) or "
        "<font face='Courier'>V</font> (vertical), and "
        "<font face='Courier'>&lt;r&gt;</font> and "
        "<font face='Courier'>&lt;c&gt;</font> are integers in the range "
        "1&ndash;8 identifying the wall slot. Example: "
        "<font face='Courier'>W H 5 5</font>.",
        s,
    ))
    story.append(R(
        "R3.4. A horizontal wall at slot <i>(r, c)</i> sits between rows "
        "<i>r</i> and <i>r+1</i>, spanning columns <i>c</i> and <i>c+1</i>. "
        "It blocks vertical movement between cell <i>(r, c)</i> and "
        "<i>(r+1, c)</i>, and between cell <i>(r, c+1)</i> and "
        "<i>(r+1, c+1)</i>.",
        s,
    ))
    story.append(R(
        "R3.5. A vertical wall at slot <i>(r, c)</i> sits between columns "
        "<i>c</i> and <i>c+1</i>, spanning rows <i>r</i> and <i>r+1</i>. "
        "It blocks horizontal movement between cell <i>(r, c)</i> and "
        "<i>(r, c+1)</i>, and between cell <i>(r+1, c)</i> and "
        "<i>(r+1, c+1)</i>.",
        s,
    ))
    story.append(R(
        "R3.6. The command <font face='Courier'>Q</font> quits the game "
        "immediately and prints <font face='Courier'>Goodbye.</font> "
        "before exiting.",
        s,
    ))
    story.append(R(
        "R3.7. Any other input is invalid. The program prints "
        "<font face='Courier'>Invalid input.</font> and re-prompts the "
        "same player without changing any game state.",
        s,
    ))

    # R4
    story.append(H2("R4. Pawn Movement", s))
    story.append(R(
        "R4.1. A move command moves the active player's pawn one cell in "
        "the chosen direction, subject to the rules below. A successful "
        "move ends the active player's turn.",
        s,
    ))
    story.append(R(
        "R4.2. The destination cell must be inside the 9&times;9 board. A "
        "move that would leave the board is rejected with "
        "<font face='Courier'>Invalid move: out of board.</font> and the "
        "same player is re-prompted.",
        s,
    ))
    story.append(R(
        "R4.3. A move is rejected with "
        "<font face='Courier'>Invalid move: blocked by wall.</font> if a "
        "wall sits on the edge between the current cell and the destination "
        "cell. The same player is re-prompted.",
        s,
    ))
    story.append(R(
        "R4.4. If the destination cell is empty (no opponent pawn), the "
        "pawn moves to that cell.",
        s,
    ))
    story.append(R(
        "R4.5. If the destination cell contains the opponent's pawn, the "
        "active pawn must instead jump or side-step:",
        s,
    ))
    story.append(SR(
        "R4.5.1. <b>Jump straight.</b> If the cell directly beyond the "
        "opponent in the same direction is on the board and there is no "
        "wall between the opponent's cell and that cell, the active pawn "
        "moves to that cell.",
        s,
    ))
    story.append(SR(
        "R4.5.2. <b>Side-step.</b> If a straight jump is not possible "
        "(because the cell beyond is off the board or a wall blocks it), "
        "the active player must move diagonally to one of the two cells "
        "adjacent to the opponent and perpendicular to the move direction, "
        "provided no wall blocks that diagonal step from the opponent's "
        "cell and the cell is on the board. In this case, the player "
        "issues the same command again, and the program performs the "
        "side-step automatically by preferring left-perpendicular if "
        "available, otherwise right-perpendicular. If neither side-step is "
        "available, the move is rejected with "
        "<font face='Courier'>Invalid move: blocked.</font>",
        s,
    ))
    story.append(R(
        "R4.6. A move is rejected with "
        "<font face='Courier'>Invalid move: blocked.</font> if rules R4.4 "
        "and R4.5 cannot place the pawn anywhere.",
        s,
    ))

    # R5
    story.append(H2("R5. Wall Placement", s))
    story.append(R(
        "R5.1. A wall command places one wall and ends the active player's "
        "turn on success.",
        s,
    ))
    story.append(R(
        "R5.2. The wall slot indices <i>(r, c)</i> must satisfy "
        "<i>1 &le; r &le; 8</i> and <i>1 &le; c &le; 8</i>. Otherwise the "
        "command is rejected with "
        "<font face='Courier'>Invalid wall: out of range.</font> and the "
        "same player is re-prompted.",
        s,
    ))
    story.append(R(
        "R5.3. The active player must have at least one wall remaining. "
        "Otherwise the command is rejected with "
        "<font face='Courier'>Invalid wall: no walls left.</font>",
        s,
    ))
    story.append(R(
        "R5.4. The new wall must not overlap any wall already placed. "
        "Specifically:",
        s,
    ))
    story.append(SR(
        "R5.4.1. Two horizontal walls overlap if their slots share at "
        "least one column position. A new horizontal wall at slot "
        "<i>(r, c)</i> is rejected if a horizontal wall already exists at "
        "<i>(r, c&minus;1)</i>, <i>(r, c)</i>, or <i>(r, c+1)</i>.",
        s,
    ))
    story.append(SR(
        "R5.4.2. Two vertical walls overlap if their slots share at least "
        "one row position. A new vertical wall at slot <i>(r, c)</i> is "
        "rejected if a vertical wall already exists at "
        "<i>(r&minus;1, c)</i>, <i>(r, c)</i>, or <i>(r+1, c)</i>.",
        s,
    ))
    story.append(SR(
        "R5.4.3. A horizontal wall at slot <i>(r, c)</i> and a vertical "
        "wall at slot <i>(r, c)</i> cross each other and may not coexist.",
        s,
    ))
    story.append(SR(
        "An overlapping placement is rejected with "
        "<font face='Courier'>Invalid wall: overlaps existing wall.</font>",
        s,
    ))
    story.append(R(
        "R5.5. The new wall must not completely block any player's path "
        "to that player's goal row. After tentatively placing the wall, "
        "the program verifies that both P1 and P2 still have at least one "
        "path of unblocked moves to their goal row. If not, the placement "
        "is rejected with "
        "<font face='Courier'>Invalid wall: blocks a player's path.</font> "
        "and the same player is re-prompted with no state change.",
        s,
    ))
    story.append(R("R5.6. After a successful placement, the active player's wall count decreases by 1.", s))

    # R6
    story.append(H2("R6. Turn Order", s))
    story.append(R("R6.1. Players alternate turns starting with P1.", s))
    story.append(R(
        "R6.2. A turn ends only when the active player issues a successful "
        "move or a successful wall placement. Rejected commands do not "
        "consume the turn.",
        s,
    ))

    # R7
    story.append(H2("R7. Win Condition and Game End", s))
    story.append(R(
        "R7.1. The game ends as soon as a player's pawn enters their goal "
        "row (row&nbsp;1 for P1, row&nbsp;9 for P2). The program prints "
        "the final board, then prints <font face='Courier'>P1 wins!</font> "
        "or <font face='Courier'>P2 wins!</font> accordingly, and exits "
        "with status code 0.",
        s,
    ))
    story.append(R(
        "R7.2. The game has no draw condition. Because R5.5 guarantees "
        "both players always have a path to their goal, the game cannot "
        "reach a deadlock.",
        s,
    ))
    story.append(R("R7.3. The <font face='Courier'>Q</font> command (R3.6) ends the game without declaring a winner.", s))

    # Example interaction
    story.append(H1("3. Example Interaction", s))
    story.append(P(
        "The program prints the initial board with "
        "<font face='Courier'>2</font> at <i>(1,&nbsp;5)</i> and "
        "<font face='Courier'>1</font> at <i>(9,&nbsp;5)</i>, all other "
        "cells <font face='Courier'>.</font>, and the prompt "
        "<font face='Courier'>P1's turn. P1 walls: 10, P2 walls: 10. &gt;</font>",
        s,
    ))
    story.append(P(
        "P1 enters <font face='Courier'>M U</font>. The program moves "
        "P1's pawn to <i>(8,&nbsp;5)</i>, prints the updated board, and "
        "prompts P2.",
        s,
    ))
    story.append(P(
        "P2 enters <font face='Courier'>M D</font>. The program moves "
        "P2's pawn to <i>(2,&nbsp;5)</i>, prints the updated board, and "
        "prompts P1.",
        s,
    ))
    story.append(P(
        "P1 enters <font face='Courier'>W H 4 5</font>. The program "
        "places a horizontal wall between rows&nbsp;4 and&nbsp;5 spanning "
        "columns&nbsp;5 and&nbsp;6, decrements P1's wall count to&nbsp;9, "
        "prints the updated board, and prompts P2.",
        s,
    ))
    story.append(P(
        "P2 enters <font face='Courier'>W H 4 5</font>. The program "
        "rejects the command with "
        "<font face='Courier'>Invalid wall: overlaps existing wall.</font> "
        "and re-prompts P2.",
        s,
    ))
    story.append(P(
        "After many turns, P1's pawn reaches row&nbsp;1. The program "
        "prints the final board followed by "
        "<font face='Courier'>P1 wins!</font> and exits.",
        s,
    ))

    return story


def main():
    styles = build_styles()
    doc = SimpleDocTemplate(
        OUT_PATH,
        pagesize=A4,
        leftMargin=2.2 * cm,
        rightMargin=2.2 * cm,
        topMargin=2.0 * cm,
        bottomMargin=2.0 * cm,
        title="CLI Quoridor — Term Project Proposal",
        author="CS-20200 Student",
    )
    story = build_story(styles)
    doc.build(story)
    print(f"Wrote {OUT_PATH}")


if __name__ == "__main__":
    main()
