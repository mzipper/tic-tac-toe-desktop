using System.Collections.ObjectModel;
using TicTacToe.Core;

namespace TicTacToe.Desktop.ViewModels;

public sealed class MainWindowViewModel : ObservableObject, IDisposable
{
    private readonly IComputerOpponent _computer;
    private readonly TimeSpan _thinkingDelay;
    private CancellationTokenSource? _turnCancellation;
    private long _revision;
    private bool _disposed;
    private int _selectedVariant;
    private int _selectedOpponent = 1;
    private int _selectedDifficulty = 1;
    private int _selectedMark;
    private bool _isThinking;
    private bool _showRules;
    private bool _showResetConfirmation;
    private bool _computerFailed;
    private string _errorMessage = string.Empty;
    private MatchSettings _activeSettings = new(GameVariant.Classic, true, Difficulty.Medium, Mark.X);

    public MainWindowViewModel(IComputerOpponent computer, TimeSpan thinkingDelay)
    {
        _computer = computer;
        _thinkingDelay = thinkingDelay;
        NewGameCommand = new RelayCommand(RequestNewGame);
        ConfirmNewGameCommand = new RelayCommand(StartNewGame);
        CancelNewGameCommand = new RelayCommand(() => ShowResetConfirmation = false);
        UndoCommand = new RelayCommand(Undo, () => CanUndo);
        OpenRulesCommand = new RelayCommand(() => ShowRules = true);
        CloseRulesCommand = new RelayCommand(() => ShowRules = false);
        RetryComputerCommand = new RelayCommand(QueueComputerTurn, () => CanRetryComputer);
        CreateBoards();
        Refresh();
    }

    public string[] VariantOptions { get; } = ["Classic · 3 × 3", "Four layers · 4 × 4 × 4"];

    public string[] OpponentOptions { get; } = ["Two players · same device", "Play the computer"];

    public string[] DifficultyOptions { get; } = ["Easy", "Medium", "Hard"];

    public string[] MarkOptions { get; } = ["X · you go first", "O · computer goes first"];

    public ObservableCollection<BoardViewModel> Boards { get; } = [];

    public ObservableCollection<string> RecentMoves { get; } = [];

    public GameState State { get; private set; } = GameState.Create(GameVariant.Classic);

    internal Task PendingComputerMove { get; private set; } = Task.CompletedTask;

    public RelayCommand NewGameCommand { get; }

    public RelayCommand ConfirmNewGameCommand { get; }

    public RelayCommand CancelNewGameCommand { get; }

    public RelayCommand UndoCommand { get; }

    public RelayCommand OpenRulesCommand { get; }

    public RelayCommand CloseRulesCommand { get; }

    public RelayCommand RetryComputerCommand { get; }

    public int SelectedVariant
    {
        get => _selectedVariant;
        set
        {
            if (SetProperty(ref _selectedVariant, value))
            {
                SetupChanged();
            }
        }
    }

    public int SelectedOpponent
    {
        get => _selectedOpponent;
        set
        {
            if (SetProperty(ref _selectedOpponent, value))
            {
                OnPropertyChanged(nameof(ShowComputerOptions));
                SetupChanged();
            }
        }
    }

    public int SelectedDifficulty
    {
        get => _selectedDifficulty;
        set
        {
            if (SetProperty(ref _selectedDifficulty, value))
            {
                SetupChanged();
            }
        }
    }

    public int SelectedMark
    {
        get => _selectedMark;
        set
        {
            if (SetProperty(ref _selectedMark, value))
            {
                SetupChanged();
            }
        }
    }

    public bool ShowComputerOptions => SelectedOpponent == 1;

    public bool IsThinking
    {
        get => _isThinking;
        private set => SetProperty(ref _isThinking, value);
    }

    public bool ShowRules
    {
        get => _showRules;
        private set
        {
            if (SetProperty(ref _showRules, value))
            {
                OnPropertyChanged(nameof(IsMainContentEnabled));
            }
        }
    }

    public bool ShowResetConfirmation
    {
        get => _showResetConfirmation;
        private set
        {
            if (SetProperty(ref _showResetConfirmation, value))
            {
                OnPropertyChanged(nameof(IsMainContentEnabled));
            }
        }
    }

    public bool IsMainContentEnabled => !ShowRules && !ShowResetConfirmation;

    public string ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool HasMoves => !State.Moves.IsEmpty;

    public bool CanUndo => !State.Moves.IsEmpty &&
        (!_activeSettings.AgainstComputer || State.Moves.Any(move => move.Player == _activeSettings.HumanMark));

    public bool CanRetryComputer => _computerFailed && !IsThinking && !State.IsFinished;

    public bool HasPendingSettings => SelectedSettings != _activeSettings;

    public string SetupHint => HasPendingSettings ? "New settings ready. Start a new game to apply." : "Settings apply when you start a new game. X always starts.";

    public int BoardColumns => State.Definition.LayerCount == 1 ? 1 : 2;

    public string GameTitle => State.Definition.Variant == GameVariant.Classic ? "Classic tic tac toe" : "Four boards. One game.";

    public string GameDescription => State.Definition.Variant == GameVariant.Classic
        ? "A familiar game. Find your three in a row."
        : "Connect four within a layer or in a straight line through layers.";

    public string MatchLabel => $"{(_activeSettings.AgainstComputer ? $"VS COMPUTER · {_activeSettings.Difficulty.ToString().ToUpperInvariant()}" : "LOCAL TWO-PLAYER")}  /  {(State.Definition.Variant == GameVariant.Classic ? "3 × 3" : "4 × 4 × 4")}";

    public string StatusTitle => State.Winner != Mark.Empty
        ? $"{State.Winner} wins!"
        : State.IsDraw ? "It's a draw."
        : IsThinking ? "Computer is thinking…"
        : _computerFailed ? "Computer move paused"
        : _activeSettings.AgainstComputer ? "Your turn" : $"{State.CurrentPlayer}'s turn";

    public string StatusDescription => State.Winner != Mark.Empty
        ? $"{PlayerName(State.Winner)} completed {(State.WinningLines.Length == 1 ? "a winning line" : $"{State.WinningLines.Length} winning lines")}. Play again?"
        : State.IsDraw ? "Every cell is filled. Start a new game for a rematch."
        : IsThinking ? $"Playing as {State.CurrentPlayer}. You can undo or start a new game."
        : _computerFailed ? "Retry the computer move, undo, or start a new game."
        : $"Place {State.CurrentPlayer} in any empty cell{(State.Definition.LayerCount > 1 ? " on any layer" : string.Empty)}.";

    public string StatusSymbol => State.Winner != Mark.Empty ? State.Winner.ToString() : State.IsDraw ? "=" : State.CurrentPlayer.ToString();

    public bool IsOTurn => StatusSymbol == "O";

    public string MoveCountLabel => $"{State.Moves.Length} / {State.Definition.CellCount} cells played";

    public string LastMoveLabel => State.Moves.IsEmpty ? "The board is yours." : $"Last move: {State.Moves[^1].Player} at {DescribeCell(State.Moves[^1].Cell)}";

    public string XPlayerLabel => PlayerName(Mark.X);

    public string OPlayerLabel => PlayerName(Mark.O);

    public void PlayCell(Cell cell)
    {
        if (_disposed || ShowRules || ShowResetConfirmation || !IsHumanTurn)
        {
            return;
        }

        MoveResult result = State.Play(cell);
        ErrorMessage = result.Error ?? string.Empty;
        if (!result.Succeeded)
        {
            return;
        }

        State = result.State;
        Refresh();
        QueueComputerTurn();
    }

    public void ResizeCells(double hostWidth, double hostHeight)
    {
        int columns = BoardColumns;
        int size = State.Definition.Size;
        double width = (hostWidth / columns) - 66;
        double height = (hostHeight / columns) - 80;
        double cellSize = Math.Clamp(Math.Floor(Math.Min(width, height) / size) - 6, 28, 116);
        foreach (CellViewModel cell in Boards.SelectMany(board => board.Cells))
        {
            cell.CellSize = cellSize;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        CancelComputerTurn();
    }

    private bool IsHumanTurn => !State.IsFinished && !IsThinking &&
        (!_activeSettings.AgainstComputer || State.CurrentPlayer == _activeSettings.HumanMark);

    private MatchSettings SelectedSettings => new(
        SelectedVariant == 0 ? GameVariant.Classic : GameVariant.Cube,
        SelectedOpponent == 1,
        (Difficulty)Math.Clamp(SelectedDifficulty, 0, 2),
        SelectedMark == 0 ? Mark.X : Mark.O);

    private void SetupChanged()
    {
        OnPropertyChanged(nameof(HasPendingSettings));
        OnPropertyChanged(nameof(SetupHint));
    }

    private void RequestNewGame()
    {
        if (!State.Moves.IsEmpty && !State.IsFinished)
        {
            ShowResetConfirmation = true;
            return;
        }

        StartNewGame();
    }

    private void StartNewGame()
    {
        CancelComputerTurn();
        _activeSettings = SelectedSettings;
        State = GameState.Create(_activeSettings.Variant);
        ShowResetConfirmation = false;
        ErrorMessage = string.Empty;
        _computerFailed = false;
        CreateBoards();
        Refresh();
        QueueComputerTurn();
    }

    private void Undo()
    {
        if (!CanUndo)
        {
            return;
        }

        CancelComputerTurn();
        int count = _activeSettings.AgainstComputer && State.CurrentPlayer == _activeSettings.HumanMark ? 2 : 1;
        State = State.Undo(count);
        ErrorMessage = string.Empty;
        _computerFailed = false;
        Refresh();
        QueueComputerTurn();
    }

    private void QueueComputerTurn()
    {
        if (_disposed || IsThinking || !_activeSettings.AgainstComputer || State.IsFinished || State.CurrentPlayer == _activeSettings.HumanMark)
        {
            return;
        }

        _computerFailed = false;
        ErrorMessage = string.Empty;
        IsThinking = true;
        var cancellation = new CancellationTokenSource();
        _turnCancellation = cancellation;
        long revision = ++_revision;
        GameState snapshot = State;
        Refresh();
        PendingComputerMove = CompleteComputerTurnAsync(snapshot, revision, cancellation);
    }

    private async Task CompleteComputerTurnAsync(GameState snapshot, long revision, CancellationTokenSource cancellation)
    {
        try
        {
            Task<Cell?> moveTask = _computer.ChooseMoveAsync(snapshot, _activeSettings.Difficulty, cancellation.Token);
            await Task.WhenAll(moveTask, Task.Delay(_thinkingDelay, cancellation.Token));
            if (_disposed || cancellation.IsCancellationRequested || revision != _revision || !ReferenceEquals(State, snapshot))
            {
                return;
            }

            Cell? move = await moveTask;
            MoveResult? result = move is { } cell ? State.Play(cell) : null;
            if (result is not { Succeeded: true })
            {
                throw new InvalidOperationException("The computer did not return a legal move.");
            }

            State = result.State;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // A reset, undo, or close owns the new state; ignore the old result.
        }
        catch (Exception exception)
        {
            if (!_disposed && revision == _revision)
            {
                System.Diagnostics.Trace.TraceError("Computer move failed: {0}", exception);
                _computerFailed = true;
                ErrorMessage = "The computer move could not finish. You can retry, undo, or start again.";
            }
        }
        finally
        {
            if (!_disposed && revision == _revision)
            {
                IsThinking = false;
                _turnCancellation = null;
                Refresh();
            }

            cancellation.Dispose();
        }
    }

    private void CancelComputerTurn()
    {
        _revision++;
        _turnCancellation?.Cancel();
        _turnCancellation = null;
        IsThinking = false;
    }

    private void CreateBoards()
    {
        Boards.Clear();
        for (int layer = 0; layer < State.Definition.LayerCount; layer++)
        {
            Boards.Add(new BoardViewModel(State.Definition, layer, PlayCell));
        }

        OnPropertyChanged(nameof(BoardColumns));
    }

    private void Refresh()
    {
        foreach (CellViewModel cell in Boards.SelectMany(board => board.Cells))
        {
            cell.Update(State, IsHumanTurn);
        }

        RecentMoves.Clear();
        foreach ((Move move, int index) in State.Moves.Select((move, index) => (move, index)).TakeLast(6).Reverse())
        {
            RecentMoves.Add($"{index + 1:00}    {move.Player}    {DescribeCell(move.Cell)}");
        }

        foreach (string property in new[]
        {
            nameof(State), nameof(GameTitle), nameof(GameDescription), nameof(MatchLabel),
            nameof(StatusTitle), nameof(StatusDescription), nameof(StatusSymbol), nameof(IsOTurn),
            nameof(MoveCountLabel), nameof(LastMoveLabel), nameof(XPlayerLabel), nameof(OPlayerLabel),
            nameof(HasMoves), nameof(CanUndo), nameof(CanRetryComputer), nameof(HasPendingSettings), nameof(SetupHint),
        })
        {
            OnPropertyChanged(property);
        }

        UndoCommand.NotifyCanExecuteChanged();
        RetryComputerCommand.NotifyCanExecuteChanged();
    }

    private string PlayerName(Mark mark) => !_activeSettings.AgainstComputer
        ? $"Player {mark}"
        : mark == _activeSettings.HumanMark ? "You" : "Computer";

    private string DescribeCell(Cell cell) => State.Definition.LayerCount == 1
        ? $"{(char)('A' + cell.Column)}{cell.Row + 1}"
        : $"L{cell.Layer + 1} · {(char)('A' + cell.Column)}{cell.Row + 1}";

    private sealed record MatchSettings(GameVariant Variant, bool AgainstComputer, Difficulty Difficulty, Mark HumanMark);
}
