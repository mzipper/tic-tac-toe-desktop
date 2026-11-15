using TicTacToe.Core;

namespace TicTacToe.Tests;

public sealed class ComputerTests
{
    private readonly ComputerOpponent _computer = new();

    [Theory]
    [InlineData(Difficulty.Easy)]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public async Task ComputerReturnsALegalMoveWithoutMutatingThePosition(Difficulty difficulty)
    {
        GameState state = RulesTests.Play(GameVariant.Cube, 0, 17, 2, 35);
        Cell? move = await _computer.ChooseMoveAsync(state, difficulty);
        Assert.NotNull(move);
        Assert.Contains(move.Value, state.GetLegalMoves());
        Assert.Equal(4, state.Moves.Length);
    }

    [Theory]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public async Task ComputerTakesACrossLayerDiagonalWin(Difficulty difficulty)
    {
        GameState state = RulesTests.Play(GameVariant.Cube, 0, 1, 21, 2, 42, 4);
        Cell? move = await _computer.ChooseMoveAsync(state, difficulty);
        Assert.Equal(new Cell(3, 3, 3), move);
        Assert.Equal(Mark.X, state.Play(move!.Value).State.Winner);
    }

    [Theory]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public async Task ComputerBlocksACrossLayerThreat(Difficulty difficulty)
    {
        GameState state = RulesTests.Play(GameVariant.Cube, 0, 1, 21, 2, 42);
        Cell? move = await _computer.ChooseMoveAsync(state, difficulty);
        Assert.Equal(new Cell(3, 3, 3), move);
    }

    [Theory]
    [InlineData(Mark.X)]
    [InlineData(Mark.O)]
    public async Task ClassicHardNeverLosesAgainstAnyHumanReply(Mark human)
    {
        var visited = new HashSet<string>();
        await Explore(GameState.Create(GameVariant.Classic));

        async Task Explore(GameState state)
        {
            string key = string.Concat(state.Cells.Select(mark => (char)('0' + (int)mark)));
            if (!visited.Add(key))
            {
                return;
            }

            if (state.IsFinished)
            {
                Assert.NotEqual(human, state.Winner);
                return;
            }

            if (state.CurrentPlayer == human)
            {
                foreach (Cell cell in state.GetLegalMoves())
                {
                    await Explore(state.Play(cell).State);
                }
            }
            else
            {
                Cell? move = await _computer.ChooseMoveAsync(state, Difficulty.Hard);
                Assert.NotNull(move);
                await Explore(state.Play(move.Value).State);
            }
        }
    }

    [Fact]
    public async Task ComputerReturnsNoMoveForAFinishedMatch()
    {
        GameState state = RulesTests.Play(GameVariant.Classic, 0, 3, 1, 4, 2);
        Assert.Null(await _computer.ChooseMoveAsync(state, Difficulty.Hard));
    }

    [Fact]
    public async Task CancellationIsHonored()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            _computer.ChooseMoveAsync(GameState.Create(GameVariant.Cube), Difficulty.Hard, cancellation.Token));
    }
}
