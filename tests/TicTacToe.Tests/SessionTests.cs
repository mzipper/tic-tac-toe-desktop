using TicTacToe.Core;
using TicTacToe.Desktop.ViewModels;

namespace TicTacToe.Tests;

public sealed class SessionTests
{
    [Theory]
    [InlineData(true, "You won!")]
    [InlineData(false, "Computer won.")]
    public async Task ComputerMatchResultsNameTheWinningPlayer(bool humanWins, string message)
    {
        using var viewModel = CreateComputerMatch(new FirstLegalOpponent());
        Cell[] moves = humanWins
            ? [new Cell(0, 1, 1), new Cell(0, 2, 0), new Cell(0, 0, 2)]
            : [new Cell(0, 2, 0), new Cell(0, 2, 1), new Cell(0, 1, 0)];
        foreach (Cell move in moves)
        {
            viewModel.PlayCell(move);
            await viewModel.PendingComputerMove;
        }

        Assert.True(viewModel.IsFinished);
        Assert.Equal(message, viewModel.StatusTitle);
        Assert.True(viewModel.PlayAgainCommand.CanExecute(null));
        Assert.False(viewModel.ShowInstruction);
        Assert.Empty(viewModel.StatusDescription);
    }

    [Fact]
    public void StartingTheFirstMatchNotifiesThatCancelIsAvailable()
    {
        using var viewModel = new MainWindowViewModel(new FirstLegalOpponent(), TimeSpan.Zero);
        bool cancelBecameAvailable = false;
        viewModel.CancelNewGameCommand.CanExecuteChanged += (_, _) =>
            cancelBecameAvailable |= viewModel.CancelNewGameCommand.CanExecute(null);
        Assert.False(viewModel.CancelNewGameCommand.CanExecute(null));
        viewModel.Setup.StartGameCommand.Execute(null);
        Assert.True(cancelBecameAvailable);
        viewModel.NewGameCommand.Execute(null);
        Assert.True(viewModel.ShowSetupDialog);
        viewModel.CancelNewGameCommand.Execute(null);
        Assert.False(viewModel.ShowSetupDialog);
    }

    [Fact]
    public void OpeningShowsModeSelectionUntilThePlayerStarts()
    {
        using var viewModel = new MainWindowViewModel(new FirstLegalOpponent(), TimeSpan.Zero);
        Assert.True(viewModel.ShowStartup);
        Assert.True(viewModel.Setup.IsChoosingMode);
        Assert.False(viewModel.HasActiveMatch);
        Assert.False(viewModel.CanUndo);
        viewModel.PlayCell(new Cell(0, 0, 0));
        Assert.Empty(viewModel.State.Moves);

        viewModel.Setup.ChooseFourBoardsCommand.Execute(null);
        Assert.True(viewModel.Setup.IsChoosingSettings);
        Assert.Equal(GameVariant.Classic, viewModel.State.Definition.Variant);
        viewModel.Setup.StartGameCommand.Execute(null);
        Assert.True(viewModel.HasActiveMatch);
        Assert.False(viewModel.ShowStartup);
        Assert.False(viewModel.ShowSetup);
        Assert.Equal(GameVariant.Cube, viewModel.State.Definition.Variant);
    }

    [Fact]
    public void BackAndHelpPreserveUnfinishedSetup()
    {
        using var viewModel = new MainWindowViewModel(new FirstLegalOpponent(), TimeSpan.Zero);
        viewModel.Setup.ChooseFourBoardsCommand.Execute(null);
        viewModel.Setup.IsHard = true;
        viewModel.Setup.IsO = true;
        viewModel.Setup.BackCommand.Execute(null);
        viewModel.Setup.ChooseClassicCommand.Execute(null);
        Assert.True(viewModel.Setup.IsHard);
        Assert.True(viewModel.Setup.IsO);
        viewModel.Setup.ChooseFourBoardsCommand.Execute(null);
        viewModel.Setup.OpenHelpCommand.Execute(null);
        Assert.True(viewModel.IsFourBoardsHelp);
        viewModel.SelectedHelpVariant = 0;
        viewModel.CloseRulesCommand.Execute(null);
        Assert.True(viewModel.ShowSetup);
        Assert.True(viewModel.Setup.IsChoosingSettings);
        Assert.Equal(1, viewModel.Setup.SelectedVariant);
        Assert.True(viewModel.Setup.IsHard);
        Assert.True(viewModel.Setup.IsO);
        Assert.False(viewModel.HasActiveMatch);
    }

    [Fact]
    public async Task OpeningSettingsKeepsTheActiveComputerTurnAlive()
    {
        var opponent = new DeferredOpponent();
        using var viewModel = CreateComputerMatch(opponent);
        viewModel.PlayCell(new Cell(0, 1, 1));
        Task turn = viewModel.PendingComputerMove;
        viewModel.NewGameCommand.Execute(null);
        Assert.True(viewModel.ShowResetConfirmation);
        Assert.False(viewModel.ShowSetup);
        viewModel.ContinueNewGameCommand.Execute(null);
        Assert.True(viewModel.Setup.IsChoosingMode);
        viewModel.Setup.ChooseFourBoardsCommand.Execute(null);
        viewModel.PlayCell(new Cell(0, 2, 2));
        Assert.Single(viewModel.State.Moves);
        opponent.Completion.SetResult(new Cell(0, 0, 0));
        await turn;
        Assert.Equal(2, viewModel.State.Moves.Length);
        Assert.Equal(GameVariant.Classic, viewModel.State.Definition.Variant);
        Assert.True(viewModel.ShowSetup);
        viewModel.CancelNewGameCommand.Execute(null);
        Assert.True(viewModel.ShowSetup);
        Assert.False(viewModel.CanDismissSetup);
        Assert.Equal(2, viewModel.State.Moves.Length);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task NewGameStartsAtModeSelectionAndKeepsTheActiveMatchAndChoices(int variant)
    {
        using var viewModel = new MainWindowViewModel(new FirstLegalOpponent(), TimeSpan.Zero);
        viewModel.Setup.SelectedVariant = variant;
        viewModel.Setup.IsHard = true;
        viewModel.Setup.StartGameCommand.Execute(null);
        viewModel.PlayCell(new Cell(0, 1, 1));
        await viewModel.PendingComputerMove;
        GameState activeMatch = viewModel.State;

        viewModel.NewGameCommand.Execute(null);
        Assert.True(viewModel.ShowResetConfirmation);
        Assert.False(viewModel.ShowSetupDialog);
        viewModel.ContinueNewGameCommand.Execute(null);
        Assert.True(viewModel.ShowSetupDialog);
        Assert.True(viewModel.Setup.IsChoosingMode);
        Assert.Equal(variant, viewModel.Setup.SelectedVariant);
        Assert.True(viewModel.Setup.IsComputer);
        Assert.True(viewModel.Setup.IsHard);
        Assert.True(viewModel.Setup.IsX);
        Assert.Same(activeMatch, viewModel.State);

        if (variant == 0) { viewModel.Setup.ChooseFourBoardsCommand.Execute(null); }
        else { viewModel.Setup.ChooseClassicCommand.Execute(null); }
        Assert.True(viewModel.Setup.IsChoosingSettings);
        Assert.Same(activeMatch, viewModel.State);
        viewModel.CancelNewGameCommand.Execute(null);
        Assert.True(viewModel.ShowSetup);
        Assert.False(viewModel.CancelNewGameCommand.CanExecute(null));
        Assert.Same(activeMatch, viewModel.State);

        viewModel.Setup.BackCommand.Execute(null);
        Assert.True(viewModel.Setup.IsChoosingMode);
        Assert.Equal(1 - variant, viewModel.Setup.SelectedVariant);
        Assert.True(viewModel.Setup.IsHard);
    }

    [Fact]
    public void ReplayUsesTheActiveSettingsAndUndoCanStillReopenAResult()
    {
        using var viewModel = CreateLocalMatch();
        foreach (Cell cell in new[] { new Cell(0, 0, 0), new Cell(0, 1, 0), new Cell(0, 0, 1), new Cell(0, 1, 1), new Cell(0, 0, 2) })
        {
            viewModel.PlayCell(cell);
        }

        Assert.True(viewModel.IsFinished);
        Assert.Equal("X wins!", viewModel.StatusTitle);
        viewModel.UndoCommand.Execute(null);
        Assert.False(viewModel.IsFinished);
        viewModel.PlayCell(new Cell(0, 0, 2));
        viewModel.Setup.SelectedVariant = 1;
        viewModel.PlayAgainCommand.Execute(null);
        Assert.Empty(viewModel.State.Moves);
        Assert.Equal(GameVariant.Classic, viewModel.State.Definition.Variant);
        Assert.False(viewModel.ShowSetup);
        Assert.False(viewModel.HasPendingSettings);
        Assert.Equal("Player X", viewModel.XPlayerLabel);
    }

    [Fact]
    public async Task ComputerStatusUsesPlayerIdentityAndNoThinkingCopy()
    {
        var opponent = new DeferredOpponent();
        using var viewModel = new MainWindowViewModel(opponent, TimeSpan.Zero);
        viewModel.Setup.IsO = true;
        viewModel.Setup.StartGameCommand.Execute(null);
        Assert.True(viewModel.IsThinking);
        Assert.Equal("Computer’s turn", viewModel.StatusTitle);
        Assert.Empty(viewModel.StatusDescription);
        Assert.Equal("Computer", viewModel.XPlayerLabel);
        Assert.Equal("You", viewModel.OPlayerLabel);
        Assert.False(viewModel.CanUndo);
        opponent.Completion.SetResult(new Cell(0, 0, 0));
        await viewModel.PendingComputerMove;
        Assert.Equal("Your turn", viewModel.StatusTitle);
        Assert.Equal("O", viewModel.StatusSymbol);
        Assert.True(viewModel.ShowInstruction);
    }

    [Fact]
    public void BrowsingHelpDoesNotChangeTheMatchOrPendingSettings()
    {
        using var viewModel = CreateLocalMatch();
        viewModel.PlayCell(new Cell(0, 0, 0));
        GameState match = viewModel.State;
        viewModel.Setup.SelectedVariant = 1;

        viewModel.OpenRulesCommand.Execute(null);
        Assert.True(viewModel.IsClassicHelp);
        viewModel.SelectedHelpVariant = 1;
        Assert.True(viewModel.IsFourBoardsHelp);
        Assert.Same(match, viewModel.State);
        Assert.Equal(1, viewModel.Setup.SelectedVariant);
        Assert.True(viewModel.HasPendingSettings);
        Assert.False(viewModel.ShowResetConfirmation);

        viewModel.SelectedHelpVariant = 0;
        viewModel.CloseRulesCommand.Execute(null);
        Assert.Same(match, viewModel.State);
        Assert.Equal(Mark.O, viewModel.State.CurrentPlayer);
    }

    [Fact]
    public void SetupChangesWaitForAnExplicitStart()
    {
        using var viewModel = new MainWindowViewModel(new DeferredOpponent(), TimeSpan.Zero);
        viewModel.Setup.SelectedVariant = 1;
        viewModel.Setup.SelectedOpponent = 0;
        Assert.Equal(GameVariant.Classic, viewModel.State.Definition.Variant);
        Assert.True(viewModel.HasPendingSettings);
        viewModel.Setup.StartGameCommand.Execute(null);
        Assert.Equal(GameVariant.Cube, viewModel.State.Definition.Variant);
        Assert.Equal(4, viewModel.Boards.Count);
        Assert.False(viewModel.HasPendingSettings);
    }

    [Fact]
    public void UnfinishedMatchIsConfirmedBeforeSetupAndStartsWithoutAnotherPrompt()
    {
        using var viewModel = CreateLocalMatch();
        viewModel.PlayCell(new Cell(0, 0, 0));
        viewModel.NewGameCommand.Execute(null);
        Assert.True(viewModel.ShowResetConfirmation);
        Assert.False(viewModel.ShowSetup);
        viewModel.Setup.StartGameCommand.Execute(null);
        Assert.Single(viewModel.State.Moves);
        viewModel.CancelNewGameCommand.Execute(null);
        Assert.False(viewModel.ShowResetConfirmation);
        Assert.False(viewModel.ShowSetup);
        Assert.Single(viewModel.State.Moves);
        viewModel.NewGameCommand.Execute(null);
        viewModel.ContinueNewGameCommand.Execute(null);
        Assert.True(viewModel.ShowSetupDialog);
        Assert.False(viewModel.ShowResetConfirmation);
        Assert.Single(viewModel.State.Moves);
        viewModel.Setup.StartGameCommand.Execute(null);
        Assert.False(viewModel.ShowResetConfirmation);
        Assert.False(viewModel.ShowSetup);
        Assert.Empty(viewModel.State.Moves);
    }

    [Fact]
    public async Task UpfrontConfirmationKeepsComputerReplyAndCancelReturnsToMatch()
    {
        var opponent = new DeferredOpponent();
        using var viewModel = CreateComputerMatch(opponent);
        viewModel.PlayCell(new Cell(0, 1, 1));
        Task turn = viewModel.PendingComputerMove;
        viewModel.NewGameCommand.Execute(null);
        viewModel.PlayCell(new Cell(0, 2, 2));
        Assert.Single(viewModel.State.Moves);
        opponent.Completion.SetResult(new Cell(0, 0, 0));
        await turn;
        Assert.True(viewModel.ShowResetConfirmation);
        Assert.Equal(2, viewModel.State.Moves.Length);
        GameState match = viewModel.State;
        viewModel.CancelNewGameCommand.Execute(null);
        Assert.False(viewModel.ShowResetConfirmation);
        Assert.False(viewModel.ShowSetup);
        Assert.Same(match, viewModel.State);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EmptyAndFinishedMatchesOpenSetupWithoutConfirmation(bool finishMatch)
    {
        using var viewModel = CreateLocalMatch();
        if (finishMatch)
        {
            foreach (Cell cell in new[] { new Cell(0, 0, 0), new Cell(0, 1, 0), new Cell(0, 0, 1), new Cell(0, 1, 1), new Cell(0, 0, 2) })
            {
                viewModel.PlayCell(cell);
            }
        }

        GameState match = viewModel.State;
        viewModel.NewGameCommand.Execute(null);
        Assert.False(viewModel.ShowResetConfirmation);
        Assert.True(viewModel.ShowSetupDialog);
        Assert.True(viewModel.Setup.IsChoosingMode);
        Assert.Same(match, viewModel.State);
    }

    [Fact]
    public void ConfirmedSetupStaysOpenThroughBackAndHelpUntilStarting()
    {
        using var viewModel = CreateLocalMatch();
        viewModel.PlayCell(new Cell(0, 0, 0));
        viewModel.NewGameCommand.Execute(null);
        Assert.True(viewModel.CanDismissSetup);
        viewModel.ContinueNewGameCommand.Execute(null);
        Assert.False(viewModel.CanDismissSetup);
        viewModel.Setup.ChooseFourBoardsCommand.Execute(null);
        viewModel.Setup.IsHard = true;
        viewModel.Setup.OpenHelpCommand.Execute(null);
        viewModel.SelectedHelpVariant = 0;
        viewModel.CloseRulesCommand.Execute(null);
        viewModel.CancelNewGameCommand.Execute(null);
        Assert.True(viewModel.ShowSetupDialog);
        Assert.True(viewModel.Setup.IsChoosingSettings);
        viewModel.Setup.BackCommand.Execute(null);
        viewModel.Setup.BackCommand.Execute(null);
        Assert.True(viewModel.ShowSetupDialog);
        Assert.True(viewModel.Setup.IsChoosingMode);
        Assert.Equal(1, viewModel.Setup.SelectedVariant);
        Assert.True(viewModel.Setup.IsHard);
        viewModel.Setup.ChooseFourBoardsCommand.Execute(null);
        viewModel.Setup.StartGameCommand.Execute(null);
        Assert.False(viewModel.ShowSetup);
        Assert.True(viewModel.CanDismissSetup);
        Assert.Empty(viewModel.State.Moves);
        viewModel.NewGameCommand.Execute(null);
        Assert.False(viewModel.ShowResetConfirmation);
        viewModel.CancelNewGameCommand.Execute(null);
        Assert.False(viewModel.ShowSetup);
    }

    [Fact]
    public async Task LateComputerResultCannotAffectANewMatch()
    {
        var opponent = new DeferredOpponent();
        using var viewModel = CreateComputerMatch(opponent);
        viewModel.PlayCell(new Cell(0, 0, 0));
        Task oldTurn = viewModel.PendingComputerMove;
        Assert.True(viewModel.IsThinking);
        viewModel.NewGameCommand.Execute(null);
        viewModel.ContinueNewGameCommand.Execute(null);
        viewModel.Setup.SelectedVariant = 1;
        viewModel.Setup.SelectedOpponent = 0;
        viewModel.Setup.StartGameCommand.Execute(null);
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
        using var viewModel = CreateComputerMatch(opponent);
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
        using var viewModel = CreateComputerMatch(new FirstLegalOpponent());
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
        viewModel.Setup.SelectedMark = 1;
        viewModel.Setup.StartGameCommand.Execute(null);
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
        using var viewModel = CreateComputerMatch(new FailingOpponent());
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

    private static MainWindowViewModel CreateComputerMatch(IComputerOpponent opponent)
    {
        var viewModel = new MainWindowViewModel(opponent, TimeSpan.Zero);
        viewModel.Setup.StartGameCommand.Execute(null);
        return viewModel;
    }

    private static MainWindowViewModel CreateLocalMatch()
    {
        var viewModel = new MainWindowViewModel(new FirstLegalOpponent(), TimeSpan.Zero);
        viewModel.Setup.SelectedOpponent = 0;
        viewModel.Setup.StartGameCommand.Execute(null);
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
