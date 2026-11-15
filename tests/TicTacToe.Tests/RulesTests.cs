using TicTacToe.Core;

namespace TicTacToe.Tests;

public sealed class RulesTests
{
    [Theory]
    [InlineData(GameVariant.Classic, 9, 8)]
    [InlineData(GameVariant.Cube, 64, 76)]
    public void DefinitionHasTheExpectedCellsAndDistinctWinningLines(GameVariant variant, int cellCount, int lineCount)
    {
        GameDefinition definition = GameDefinition.For(variant);
        Assert.Equal(cellCount, definition.CellCount);
        Assert.Equal(lineCount, definition.WinningLines.Length);
        Assert.Equal(lineCount, definition.WinningLines.Select(line => string.Join(',', line.Select(definition.GetIndex).Order())).Distinct().Count());
        Assert.All(definition.WinningLines, line =>
        {
            Assert.Equal(definition.Size, line.Length);
            Assert.All(line, cell => Assert.True(definition.Contains(cell)));
        });
    }

    [Fact]
    public void CubeLinesMatchAnIndependentGeometricOracle()
    {
        GameDefinition definition = GameDefinition.Cube;
        var expected = new HashSet<string>();
        // Enumerate all sets of four cells, independently of the production direction generator.
        for (int a = 0; a < 61; a++)
        {
            for (int b = a + 1; b < 62; b++)
            {
                for (int c = b + 1; c < 63; c++)
                {
                    for (int d = c + 1; d < 64; d++)
                    {
                        Cell[] cells = [definition.GetCell(a), definition.GetCell(b), definition.GetCell(c), definition.GetCell(d)];
                        if (EquallySpaced(cells.Select(cell => cell.Layer).ToArray()) &&
                            EquallySpaced(cells.Select(cell => cell.Row).ToArray()) &&
                            EquallySpaced(cells.Select(cell => cell.Column).ToArray()))
                        {
                            expected.Add($"{a},{b},{c},{d}");
                        }
                    }
                }
            }
        }

        string[] actual = definition.WinningLines.Select(line => string.Join(',', line.Select(definition.GetIndex).Order())).ToArray();
        Assert.Equal(76, expected.Count);
        Assert.True(expected.SetEquals(actual));
    }

    [Theory]
    [InlineData(GameVariant.Classic)]
    [InlineData(GameVariant.Cube)]
    public void EveryWinningLineEndsTheMatch(GameVariant variant)
    {
        GameDefinition definition = GameDefinition.For(variant);
        foreach (System.Collections.Immutable.ImmutableArray<Cell> line in definition.WinningLines)
        {
            GameState state = GameState.Create(variant);
            Cell[] fillers = Enumerable.Range(0, definition.CellCount).Select(definition.GetCell).Where(cell => !line.Contains(cell)).ToArray();
            for (int index = 0; index < line.Length; index++)
            {
                state = state.Play(line[index]).State;
                if (index < line.Length - 1)
                {
                    Assert.False(state.IsFinished);
                    state = state.Play(fillers[index]).State;
                }
            }

            Assert.Equal(Mark.X, state.Winner);
            Assert.True(state.IsFinished);
            Assert.Contains(state.WinningLines, candidate => candidate.ToHashSet().SetEquals(line));
            Assert.Empty(state.GetLegalMoves());
            Assert.False(state.Play(fillers[^1]).Succeeded);
        }
    }

    [Fact]
    public void InvalidMovesPreserveStateAndTurn()
    {
        GameState initial = GameState.Create(GameVariant.Classic);
        Assert.Equal(Mark.X, initial.CurrentPlayer);
        GameState played = initial.Play(new Cell(0, 0, 0)).State;
        Assert.Equal(Mark.O, played.CurrentPlayer);
        Assert.Equal(Mark.Empty, initial[new Cell(0, 0, 0)]);
        MoveResult occupied = played.Play(new Cell(0, 0, 0));
        Assert.False(occupied.Succeeded);
        Assert.Same(played, occupied.State);
        Assert.False(played.Play(new Cell(1, 0, 0)).Succeeded);
        Assert.False(played.Play(new Cell(0, -1, 0)).Succeeded);
        Assert.Equal(Mark.O, played.CurrentPlayer);
    }

    [Fact]
    public void AnyEmptyLayerCanBePlayedWithoutAFollowBoardRule()
    {
        GameState state = GameState.Create(GameVariant.Cube);
        state = state.Play(new Cell(3, 0, 0)).State;
        MoveResult next = state.Play(new Cell(1, 3, 2));
        Assert.True(next.Succeeded);
        Assert.Equal(Mark.O, next.State[new Cell(1, 3, 2)]);
    }

    [Fact]
    public void ClassicFullBoardCanDrawAndUndoReopensIt()
    {
        GameState state = Play(GameVariant.Classic, 0, 1, 2, 4, 3, 5, 7, 6, 8);
        Assert.True(state.IsDraw);
        Assert.Equal(Mark.Empty, state.Winner);
        GameState undone = state.Undo();
        Assert.False(undone.IsFinished);
        Assert.Equal(Mark.X, undone.CurrentPlayer);
        Assert.Equal(8, undone.Moves.Length);
    }

    [Fact]
    public void UndoRemovesAWinAndCanRemoveTheWholeHistory()
    {
        GameState state = Play(GameVariant.Classic, 0, 3, 1, 4, 2);
        Assert.Equal(Mark.X, state.Winner);
        GameState undone = state.Undo();
        Assert.False(undone.IsFinished);
        Assert.Empty(undone.WinningLines);
        Assert.Equal(Mark.X, undone.CurrentPlayer);
        Assert.Empty(state.Undo(20).Moves);
        Assert.Throws<ArgumentOutOfRangeException>(() => state.Undo(0));
    }

    [Fact]
    public void AFullBoardWinTakesPrecedenceOverDrawAndReportsBothDiagonals()
    {
        GameState state = Play(GameVariant.Classic, 0, 1, 2, 3, 6, 5, 8, 7, 4);
        Assert.Equal(Mark.X, state.Winner);
        Assert.False(state.IsDraw);
        Assert.Equal(2, state.WinningLines.Length);
    }

    [Fact]
    public void AllSixtyFourCellsCanBeFilledWithoutAWinningLine()
    {
        int[] xCells = [1, 6, 8, 9, 11, 13, 14, 15, 17, 18, 20, 21, 22, 24, 27, 29, 33, 36, 37, 41, 42, 43, 44, 46, 47, 48, 51, 55, 56, 57, 58, 62];
        int[] oCells = [0, 2, 3, 4, 5, 7, 10, 12, 16, 19, 23, 25, 26, 28, 30, 31, 32, 34, 35, 38, 39, 40, 45, 49, 50, 52, 53, 54, 59, 60, 61, 63];
        int[] moves = xCells.Zip(oCells, (x, o) => new[] { x, o }).SelectMany(pair => pair).ToArray();
        GameState state = Play(GameVariant.Cube, moves);
        Assert.True(state.IsDraw);
        Assert.Equal(64, state.Moves.Length);
        Assert.Equal(Mark.Empty, state.Winner);
    }

    internal static GameState Play(GameVariant variant, params int[] indices)
    {
        GameState state = GameState.Create(variant);
        foreach (int index in indices)
        {
            MoveResult result = state.Play(state.Definition.GetCell(index));
            Assert.True(result.Succeeded, result.Error);
            state = result.State;
        }

        return state;
    }

    private static bool EquallySpaced(int[] values) => values[1] - values[0] == values[2] - values[1] &&
        values[2] - values[1] == values[3] - values[2];
}
