using System.Collections.Immutable;

namespace TicTacToe.Core;

public sealed class GameState
{
    private GameState(
        GameDefinition definition,
        ImmutableArray<Mark> cells,
        ImmutableArray<Move> moves,
        Mark winner,
        ImmutableArray<ImmutableArray<Cell>> winningLines)
    {
        Definition = definition;
        Cells = cells;
        Moves = moves;
        Winner = winner;
        WinningLines = winningLines;
    }

    public GameDefinition Definition { get; }

    public ImmutableArray<Mark> Cells { get; }

    public ImmutableArray<Move> Moves { get; }

    public ImmutableArray<ImmutableArray<Cell>> WinningLines { get; }

    public Mark Winner { get; }

    public Mark CurrentPlayer => Moves.Length % 2 == 0 ? Mark.X : Mark.O;

    public bool IsDraw => Winner == Mark.Empty && Moves.Length == Definition.CellCount;

    public bool IsFinished => Winner != Mark.Empty || IsDraw;

    public Mark this[Cell cell] => Cells[Definition.GetIndex(cell)];

    public static GameState Create(GameVariant variant) => new(
        GameDefinition.For(variant),
        ImmutableArray.CreateRange(Enumerable.Repeat(Mark.Empty, GameDefinition.For(variant).CellCount)),
        [],
        Mark.Empty,
        []);

    public MoveResult Play(Cell cell)
    {
        if (IsFinished)
        {
            return new MoveResult(this, false, "This match has ended. Start a new game to play again.");
        }

        if (!Definition.Contains(cell))
        {
            return new MoveResult(this, false, "That cell is outside the board.");
        }

        int index = Definition.GetIndex(cell);
        if (Cells[index] != Mark.Empty)
        {
            return new MoveResult(this, false, "That cell is already occupied.");
        }

        ImmutableArray<Mark> nextCells = Cells.SetItem(index, CurrentPlayer);
        ImmutableArray<ImmutableArray<Cell>> wins = Definition.WinningLines
            .Where(line => line.Contains(cell) && line.All(position => nextCells[Definition.GetIndex(position)] == CurrentPlayer))
            .ToImmutableArray();
        var next = new GameState(
            Definition,
            nextCells,
            Moves.Add(new Move(cell, CurrentPlayer)),
            wins.IsEmpty ? Mark.Empty : CurrentPlayer,
            wins);
        return new MoveResult(next, true, null);
    }

    public GameState Undo(int moveCount = 1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(moveCount, 1);
        GameState previous = Create(Definition.Variant);
        foreach (Move move in Moves.Take(Math.Max(0, Moves.Length - moveCount)))
        {
            previous = previous.Play(move.Cell).State;
        }

        return previous;
    }

    public IEnumerable<Cell> GetLegalMoves() => IsFinished
        ? []
        : Enumerable.Range(0, Cells.Length)
            .Where(index => Cells[index] == Mark.Empty)
            .Select(Definition.GetCell);
}

public sealed record MoveResult(GameState State, bool Succeeded, string? Error);
