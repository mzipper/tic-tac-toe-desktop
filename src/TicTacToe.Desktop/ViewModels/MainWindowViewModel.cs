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
    private bool _hasActiveMatch;
    private bool _showSetup = true;
    private int _selectedHelpVariant;
    private bool _isThinking;
    private bool _showRules;
    private bool _showResetConfirmation;
    private bool _hasConfirmedNewGame;
    private bool _computerFailed;
    private string _errorMessage = string.Empty;
    private MatchSettings _activeSettings = new(GameVariant.Classic, true, Difficulty.Medium, Mark.X);

    public MainWindowViewModel(IComputerOpponent computer, TimeSpan thinkingDelay)
    {
        _computer = computer;
        _thinkingDelay = thinkingDelay;
        Setup = new GameSetupViewModel(RequestStartGame, OpenRules);
        Setup.SettingsChanged += OnSetupSettingsChanged;
        NewGameCommand = new RelayCommand(RequestNewGame, () => HasActiveMatch && IsMainContentEnabled && !ShowSetup);
        ContinueNewGameCommand = new RelayCommand(ConfirmNewGameSetup, () => ShowResetConfirmation);
        CancelNewGameCommand = new RelayCommand(CloseSetup, () => CanDismissSetup);
        PlayAgainCommand = new RelayCommand(() => StartNewGame(_activeSettings), () => IsFinished && IsMainContentEnabled && !ShowSetup);
        UndoCommand = new RelayCommand(Undo, () => CanUndo);
        OpenRulesCommand = new RelayCommand(OpenRules);
        CloseRulesCommand = new RelayCommand(() => ShowRules = false);
        RetryComputerCommand = new RelayCommand(QueueComputerTurn, () => CanRetryComputer);
        CreateBoards();
        Refresh();
    }

    public GameSetupViewModel Setup { get; }

    public int SelectedHelpVariant
    {
        get => _selectedHelpVariant;
        set
        {
            if (SetProperty(ref _selectedHelpVariant, value))
            {
                OnPropertyChanged(nameof(IsClassicHelp));
                OnPropertyChanged(nameof(IsFourBoardsHelp));
            }
        }
    }

    public bool IsClassicHelp => SelectedHelpVariant == 0;

    public bool IsFourBoardsHelp => SelectedHelpVariant == 1;

    public ObservableCollection<BoardViewModel> Boards { get; } = [];

    public RulesExamplesViewModel RulesExamples { get; } = new();

    public GameState State { get; private set; } = GameState.Create(GameVariant.Classic);

    internal Task PendingComputerMove { get; private set; } = Task.CompletedTask;

    public RelayCommand NewGameCommand { get; }

    public RelayCommand ContinueNewGameCommand { get; }

    public RelayCommand CancelNewGameCommand { get; }

    public RelayCommand PlayAgainCommand { get; }

    public RelayCommand UndoCommand { get; }

    public RelayCommand OpenRulesCommand { get; }

    public RelayCommand CloseRulesCommand { get; }

    public RelayCommand RetryComputerCommand { get; }

    public bool HasActiveMatch
    {
        get => _hasActiveMatch;
        private set
        {
            if (SetProperty(ref _hasActiveMatch, value))
            {
                NotifyScreenChanged();
            }
        }
    }

    public bool ShowSetup
    {
        get => _showSetup;
        private set
        {
            if (SetProperty(ref _showSetup, value))
            {
                NotifyScreenChanged();
            }
        }
    }

    public bool ShowStartup => !HasActiveMatch;
    public bool ShowSetupDialog => HasActiveMatch && ShowSetup && !ShowRules && !ShowResetConfirmation;
    public bool CanDismissSetup => HasActiveMatch && !_hasConfirmedNewGame;
    public bool IsFinished => HasActiveMatch && State.IsFinished;
    public bool ShowInstruction => HasActiveMatch && !State.IsFinished && !IsThinking && !_computerFailed;
    public string HelpReturnLabel => ShowSetup ? Setup.IsChoosingMode ? "Back to Game Modes" : "Back to Settings" : "Back to Game";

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
                NotifyScreenChanged();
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
                NotifyScreenChanged();
            }
        }
    }

    public bool IsMainContentEnabled => !ShowRules && !ShowResetConfirmation && !(HasActiveMatch && ShowSetup);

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

    public bool CanUndo => HasActiveMatch && IsMainContentEnabled && !ShowSetup && !State.Moves.IsEmpty &&
        (!_activeSettings.AgainstComputer || State.Moves.Any(move => move.Player == _activeSettings.HumanMark));

    public bool CanRetryComputer => _computerFailed && !IsThinking && !State.IsFinished;

    public bool HasPendingSettings => Setup.Settings != _activeSettings;

    public bool IsFourBoards => State.Definition.Variant == GameVariant.Cube;

    public string GameTitle => IsFourBoards ? "Four boards" : "Classic";

    public string GameDescription => State.Definition.Variant == GameVariant.Classic
        ? "Get three in a row."
        : "Get four in a straight line.";

    public bool HasComputerOpponent => _activeSettings.AgainstComputer;

    public string UndoToolTip => HasComputerOpponent
        ? "Undo your last move and the computer’s reply (Ctrl+Z)"
        : "Undo the last move (Ctrl+Z)";

    public string OpponentLabel => HasComputerOpponent ? "Computer" : "Another player";

    public string DifficultyLabel => _activeSettings.Difficulty.ToString();

    public string MatchLabel => HasComputerOpponent ? $"{OpponentLabel} · {DifficultyLabel}" : OpponentLabel;

    public string StatusTitle => State.Winner != Mark.Empty
        ? !_activeSettings.AgainstComputer ? $"{State.Winner} wins!" : State.Winner == _activeSettings.HumanMark ? "You won!" : "Computer won."
        : State.IsDraw ? "It's a draw."
        : IsThinking ? "Computer’s turn"
        : _computerFailed ? "Computer move paused"
        : _activeSettings.AgainstComputer ? "Your turn" : $"{State.CurrentPlayer}’s turn";

    public string StatusDescription => State.IsFinished || IsThinking ? string.Empty
        : _computerFailed ? "Retry the computer move, undo, or start a new game."
        : $"Choose an empty square{(IsFourBoards ? " on any board" : string.Empty)}.";

    public string StatusSymbol => State.Winner != Mark.Empty ? State.Winner.ToString() : State.IsDraw ? "=" : State.CurrentPlayer.ToString();

    public bool IsOTurn => StatusSymbol == "O";

    public string LastMoveLabel => State.Moves.IsEmpty ? "X goes first." :
        $"Last move: {State.Moves[^1].Player}{(IsFourBoards ? $" on Board {State.Moves[^1].Cell.Layer + 1}" : string.Empty)}.";

    public string XPlayerLabel => PlayerName(Mark.X);

    public string OPlayerLabel => PlayerName(Mark.O);

    public void PlayCell(Cell cell)
    {
        if (_disposed || !HasActiveMatch || ShowSetup || ShowRules || ShowResetConfirmation || !IsHumanTurn)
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
        int boardCount = State.Definition.LayerCount;
        int size = State.Definition.Size;
        const double boardPadding = 16;
        const double boardGap = 8;
        const double squareSpacing = 4;
        double width = hostWidth - (IsFourBoards ? 86 : 22);
        double height = (hostHeight - ((boardCount - 1) * boardGap)) / boardCount - boardPadding;
        double cellSize = Math.Clamp(Math.Floor(Math.Min(width, height) / size) - squareSpacing, 16, IsFourBoards ? 64 : 116);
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
        Setup.SettingsChanged -= OnSetupSettingsChanged;
        CancelComputerTurn();
    }

    private bool IsHumanTurn => !State.IsFinished && !IsThinking &&
        (!_activeSettings.AgainstComputer || State.CurrentPlayer == _activeSettings.HumanMark);

    private void OnSetupSettingsChanged(object? sender, EventArgs eventArgs)
    {
        OnPropertyChanged(nameof(HasPendingSettings));
    }

    private void RequestNewGame()
    {
        if (!State.Moves.IsEmpty && !State.IsFinished)
        {
            ShowResetConfirmation = true;
            return;
        }

        OpenSetup();
    }

    private void ConfirmNewGameSetup()
    {
        _hasConfirmedNewGame = true;
        OpenSetup();
    }

    private void OpenSetup()
    {
        Setup.Load(_activeSettings);
        Setup.ShowModeSelection();
        ShowSetup = true;
        ShowResetConfirmation = false;
    }

    private void CloseSetup()
    {
        ShowResetConfirmation = false;
        ShowSetup = false;
        Refresh();
    }

    private void OpenRules()
    {
        SelectedHelpVariant = ShowSetup ? Setup.SelectedVariant : IsFourBoards ? 1 : 0;
        ShowRules = true;
    }

    private void RequestStartGame()
    {
        if (_disposed || !ShowSetup || ShowRules || ShowResetConfirmation)
        {
            return;
        }

        StartNewGame(Setup.Settings);
    }

    private void StartNewGame(MatchSettings settings)
    {
        CancelComputerTurn();
        _hasConfirmedNewGame = false;
        _activeSettings = settings;
        State = GameState.Create(_activeSettings.Variant);
        Setup.Load(settings);
        HasActiveMatch = true;
        ShowSetup = false;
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
        if (_disposed || !HasActiveMatch || IsThinking || !_activeSettings.AgainstComputer || State.IsFinished || State.CurrentPlayer == _activeSettings.HumanMark)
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

        OnPropertyChanged(nameof(IsFourBoards));
    }

    private void Refresh()
    {
        foreach (CellViewModel cell in Boards.SelectMany(board => board.Cells))
        {
            cell.Update(State, IsHumanTurn);
        }

        foreach (string property in new[]
        {
            nameof(State), nameof(GameTitle), nameof(GameDescription), nameof(MatchLabel),
            nameof(HasComputerOpponent), nameof(UndoToolTip), nameof(OpponentLabel), nameof(DifficultyLabel),
            nameof(StatusTitle), nameof(StatusDescription), nameof(StatusSymbol), nameof(IsOTurn),
            nameof(LastMoveLabel), nameof(XPlayerLabel), nameof(OPlayerLabel),
            nameof(HasMoves), nameof(CanUndo), nameof(CanRetryComputer), nameof(HasPendingSettings), nameof(IsFinished), nameof(ShowInstruction),
        })
        {
            OnPropertyChanged(property);
        }

        UndoCommand.NotifyCanExecuteChanged();
        RetryComputerCommand.NotifyCanExecuteChanged();
        PlayAgainCommand.NotifyCanExecuteChanged();
    }

    private string PlayerName(Mark mark) => !_activeSettings.AgainstComputer
        ? $"Player {mark}"
        : mark == _activeSettings.HumanMark ? "You" : "Computer";

    private void NotifyScreenChanged()
    {
        foreach (string property in new[] { nameof(ShowStartup), nameof(ShowSetupDialog), nameof(CanDismissSetup), nameof(IsMainContentEnabled), nameof(CanUndo), nameof(HelpReturnLabel) })
        {
            OnPropertyChanged(property);
        }

        NewGameCommand.NotifyCanExecuteChanged();
        UndoCommand.NotifyCanExecuteChanged();
        PlayAgainCommand.NotifyCanExecuteChanged();
        ContinueNewGameCommand.NotifyCanExecuteChanged();
        CancelNewGameCommand.NotifyCanExecuteChanged();
    }
}
