using TicTacToe.Core;
using TicTacToe.Desktop.ViewModels;

namespace TicTacToe.Tests;

public sealed class SessionTests
{
    [Fact]
    public void BrowsingHelpDoesNotChangeTheMatchOrPendingSettings()
    {
        using var viewModel = CreateLocalMatch();
        viewModel.PlayCell(new Cell(0, 0, 0));
        GameState match = viewModel.State;
        viewModel.SelectedVariant = 1;

        viewModel.OpenRulesCommand.Execute(null);
        Assert.True(viewModel.IsClassicHelp);
        viewModel.SelectedHelpVariant = 1;
        Assert.True(viewModel.IsFourBoardsHelp);
        Assert.Same(match, viewModel.State);
        Assert.Equal(1, viewModel.SelectedVariant);
        Assert.True(viewModel.HasPendingSettings);
        Assert.False(viewModel.ShowResetConfirmation);

        viewModel.SelectedHelpVariant = 0;
        viewModel.CloseRulesCommand.Execute(null);
        Assert.Same(match, viewModel.State);
        Assert.Equal(Mark.O, viewModel.State.CurrentPlayer);
    }

    [Fact]
    public void SetupChangesWaitForAnExplicitNewGame()
    {
        using var viewModel = new MainWindowViewModel(new DeferredOpponent(), TimeSpan.Zero);
        viewModel.SelectedVariant = 1;
        viewModel.SelectedOpponent = 0;
        Assert.Equal(GameVariant.Classic, viewModel.State.Definition.Variant);
        Assert.True(viewModel.HasPendingSettings);
        viewModel.NewGameCommand.Execute(null);
        Assert.Equal(GameVariant.Cube, viewModel.State.Definition.Variant);
        Assert.Equal(4, viewModel.Boards.Count);
        Assert.False(viewModel.HasPendingSettings);
    }

    [Fact]
    public void ResetRequiresConfirmationDuringAnUnfinishedMatch()
    {
        using var viewModel = CreateLocalMatch();
        viewModel.PlayCell(new Cell(0, 0, 0));
        viewModel.NewGameCommand.Execute(null);
        Assert.True(viewModel.ShowResetConfirmation);
        Assert.Single(viewModel.State.Moves);
        viewModel.CancelNewGameCommand.Execute(null);
        Assert.Single(viewModel.State.Moves);
        viewModel.NewGameCommand.Execute(null);
        viewModel.ConfirmNewGameCommand.Execute(null);
        Assert.Empty(viewModel.State.Moves);
    }

    [Fact]
    public async Task LateComputerResultCannotAffectANewMatch()
    {
        var opponent = new DeferredOpponent();
        using var viewModel = new MainWindowViewModel(opponent, TimeSpan.Zero);
        viewModel.PlayCell(new Cell(0, 0, 0));
        Task oldTurn = viewModel.PendingComputerMove;
        Assert.True(viewModel.IsThinking);
        viewModel.SelectedVariant = 1;
        viewModel.SelectedOpponent = 0;
        viewModel.NewGameCommand.Execute(null);
        viewModel.ConfirmNewGameCommand.Execute(null);
        opponent.Completion.SetResult(new Cell(0, 0, 1));
        await oldTurn;
        Assert.Empty(viewModel.State.Moves);
        Assert.Equal(GameVariant.Cube, viewModel.State.Definition.Variant);
        Assert.False(viewModel.IsThinking);
    }

    [Fact]
    public async Task UndoDuringThinkingCancelsTheWholeHumanTurn()
    {
        var opponent = new DeferredOpponent();
        using var viewModel = new MainWindowViewModel(opponent, TimeSpan.Zero);
        viewModel.PlayCell(new Cell(0, 0, 0));
        Task oldTurn = viewModel.PendingComputerMove;
        viewModel.UndoCommand.Execute(null);
        opponent.Completion.SetResult(new Cell(0, 0, 1));
        await oldTurn;
        Assert.Empty(viewModel.State.Moves);
        Assert.Equal(Mark.X, viewModel.State.CurrentPlayer);
        Assert.False(viewModel.IsThinking);
    }

    [Fact]
    public async Task UndoAfterAComputerReplyTakesBackBothMoves()
    {
        using var viewModel = new MainWindowViewModel(new FirstLegalOpponent(), TimeSpan.Zero);
        viewModel.PlayCell(new Cell(0, 1, 1));
        await viewModel.PendingComputerMove;
        Assert.Equal(2, viewModel.State.Moves.Length);
        viewModel.UndoCommand.Execute(null);
        Assert.Empty(viewModel.State.Moves);
    }

    [Fact]
    public async Task ChoosingOMakesTheComputerStartAndOpeningAloneCannotBeUndone()
    {
        using var viewModel = new MainWindowViewModel(new FirstLegalOpponent(), TimeSpan.Zero);
        viewModel.SelectedMark = 1;
        viewModel.NewGameCommand.Execute(null);
        await viewModel.PendingComputerMove;
        Assert.Single(viewModel.State.Moves);
        Assert.Equal(Mark.O, viewModel.State.CurrentPlayer);
        Assert.False(viewModel.CanUndo);
        viewModel.PlayCell(new Cell(0, 1, 1));
        await viewModel.PendingComputerMove;
        viewModel.UndoCommand.Execute(null);
        Assert.Single(viewModel.State.Moves);
        Assert.Equal(Mark.O, viewModel.State.CurrentPlayer);
    }

    [Fact]
    public async Task AComputerFailureIsRecoverable()
    {
        using var viewModel = new MainWindowViewModel(new FailingOpponent(), TimeSpan.Zero);
        viewModel.PlayCell(new Cell(0, 0, 0));
        await viewModel.PendingComputerMove;
        Assert.False(viewModel.IsThinking);
        Assert.True(viewModel.CanRetryComputer);
        Assert.True(viewModel.HasError);
        viewModel.UndoCommand.Execute(null);
        Assert.Empty(viewModel.State.Moves);
        Assert.False(viewModel.HasError);
    }

    [Fact]
    public void RulesBlockBoardInputAndLocalUndoRemovesOneMove()
    {
        using var viewModel = CreateLocalMatch();
        viewModel.OpenRulesCommand.Execute(null);
        viewModel.PlayCell(new Cell(0, 0, 0));
        Assert.Empty(viewModel.State.Moves);
        viewModel.CloseRulesCommand.Execute(null);
        viewModel.PlayCell(new Cell(0, 0, 0));
        viewModel.PlayCell(new Cell(0, 1, 1));
        viewModel.UndoCommand.Execute(null);
        Assert.Single(viewModel.State.Moves);
    }

    private static MainWindowViewModel CreateLocalMatch()
    {
        var viewModel = new MainWindowViewModel(new FirstLegalOpponent(), TimeSpan.Zero) { SelectedOpponent = 0 };
        viewModel.NewGameCommand.Execute(null);
        return viewModel;
    }

    private sealed class DeferredOpponent : IComputerOpponent
    {
        public TaskCompletionSource<Cell?> Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<Cell?> ChooseMoveAsync(GameState state, Difficulty difficulty, CancellationToken cancellationToken = default) => Completion.Task;
    }

    private sealed class FirstLegalOpponent : IComputerOpponent
    {
        public Task<Cell?> ChooseMoveAsync(GameState state, Difficulty difficulty, CancellationToken cancellationToken = default) =>
            Task.FromResult<Cell?>(state.GetLegalMoves().First());
    }

    private sealed class FailingOpponent : IComputerOpponent
    {
        public Task<Cell?> ChooseMoveAsync(GameState state, Difficulty difficulty, CancellationToken cancellationToken = default) =>
            Task.FromException<Cell?>(new InvalidOperationException("Test failure"));
    }
}
