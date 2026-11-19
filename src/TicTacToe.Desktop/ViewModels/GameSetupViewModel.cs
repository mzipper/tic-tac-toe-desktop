using TicTacToe.Core;

namespace TicTacToe.Desktop.ViewModels;

public sealed class GameSetupViewModel : ObservableObject
{
    private int _selectedVariant;
    private int _selectedOpponent = 1;
    private int _selectedDifficulty = 1;
    private int _selectedMark;
    private bool _isChoosingMode = true;

    public GameSetupViewModel(Action startGame, Action openHelp)
    {
        ChooseClassicCommand = new RelayCommand(() => ChooseMode(0));
        ChooseFourBoardsCommand = new RelayCommand(() => ChooseMode(1));
        BackCommand = new RelayCommand(ShowModeSelection);
        StartGameCommand = new RelayCommand(startGame);
        OpenHelpCommand = new RelayCommand(openHelp);
    }

    public event EventHandler? SettingsChanged;

    public RelayCommand ChooseClassicCommand { get; }
    public RelayCommand ChooseFourBoardsCommand { get; }
    public RelayCommand BackCommand { get; }
    public RelayCommand StartGameCommand { get; }
    public RelayCommand OpenHelpCommand { get; }

    public IReadOnlyList<PreviewBoardViewModel> ClassicPreview { get; } = CreatePreview(GameDefinition.Classic);
    public IReadOnlyList<PreviewBoardViewModel> FourBoardsPreview { get; } = CreatePreview(GameDefinition.Cube);

    public bool IsChoosingMode
    {
        get => _isChoosingMode;
        private set
        {
            if (SetProperty(ref _isChoosingMode, value))
            {
                OnPropertyChanged(nameof(IsChoosingSettings));
            }
        }
    }

    public bool IsChoosingSettings => !IsChoosingMode;

    public int SelectedVariant
    {
        get => _selectedVariant;
        set
        {
            if (SetProperty(ref _selectedVariant, Math.Clamp(value, 0, 1)))
            {
                NotifySettingsChanged();
            }
        }
    }

    public int SelectedOpponent
    {
        get => _selectedOpponent;
        set
        {
            if (SetProperty(ref _selectedOpponent, Math.Clamp(value, 0, 1)))
            {
                NotifySettingsChanged();
            }
        }
    }

    public int SelectedDifficulty
    {
        get => _selectedDifficulty;
        set
        {
            if (SetProperty(ref _selectedDifficulty, Math.Clamp(value, 0, 2)))
            {
                NotifySettingsChanged();
            }
        }
    }

    public int SelectedMark
    {
        get => _selectedMark;
        set
        {
            if (SetProperty(ref _selectedMark, Math.Clamp(value, 0, 1)))
            {
                NotifySettingsChanged();
            }
        }
    }

    public bool IsComputer
    {
        get => SelectedOpponent == 1;
        set { if (value) { SelectedOpponent = 1; } }
    }

    public bool IsAnotherPlayer
    {
        get => SelectedOpponent == 0;
        set { if (value) { SelectedOpponent = 0; } }
    }

    public bool IsEasy
    {
        get => SelectedDifficulty == 0;
        set { if (value) { SelectedDifficulty = 0; } }
    }

    public bool IsMedium
    {
        get => SelectedDifficulty == 1;
        set { if (value) { SelectedDifficulty = 1; } }
    }

    public bool IsHard
    {
        get => SelectedDifficulty == 2;
        set { if (value) { SelectedDifficulty = 2; } }
    }

    public bool IsX
    {
        get => SelectedMark == 0;
        set { if (value) { SelectedMark = 0; } }
    }

    public bool IsO
    {
        get => SelectedMark == 1;
        set { if (value) { SelectedMark = 1; } }
    }

    public string ModeTitle => SelectedVariant == 0 ? "Classic · 3×3" : "Four Boards · 4×4 each";
    public string ModeDescription => SelectedVariant == 0 ? "One board. Get three in a row." : "Four boards, one game. Get four in a straight line.";
    public string DifficultyDescription => SelectedDifficulty switch
    {
        0 => "A relaxed opponent.",
        2 => SelectedVariant == 0 ? "Unbeatable. Try for a draw." : "The strongest opponent. It can still be beaten.",
        _ => "Looks for chances to win and block you.",
    };

    public string Summary => $"{ModeTitle} · {(IsComputer ? $"Computer · {(Difficulty)SelectedDifficulty} · You play {(IsX ? "X" : "O")}" : "Another player")}";

    internal MatchSettings Settings => new(SelectedVariant == 0 ? GameVariant.Classic : GameVariant.Cube,
        IsComputer, (Difficulty)SelectedDifficulty, IsX ? Mark.X : Mark.O);

    internal void Load(MatchSettings settings)
    {
        SelectedVariant = settings.Variant == GameVariant.Classic ? 0 : 1;
        SelectedOpponent = settings.AgainstComputer ? 1 : 0;
        SelectedDifficulty = (int)settings.Difficulty;
        SelectedMark = settings.HumanMark == Mark.X ? 0 : 1;
        ShowSettings();
    }

    internal void ShowSettings() => IsChoosingMode = false;

    internal void ShowModeSelection() => IsChoosingMode = true;

    private void ChooseMode(int variant)
    {
        SelectedVariant = variant;
        ShowSettings();
    }

    private void NotifySettingsChanged()
    {
        foreach (string property in new[] { nameof(IsComputer), nameof(IsAnotherPlayer), nameof(IsEasy), nameof(IsMedium), nameof(IsHard),
            nameof(IsX), nameof(IsO), nameof(ModeTitle), nameof(ModeDescription), nameof(DifficultyDescription), nameof(Summary) })
        {
            OnPropertyChanged(property);
        }

        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    private static IReadOnlyList<PreviewBoardViewModel> CreatePreview(GameDefinition definition) =>
        Enumerable.Range(0, definition.LayerCount).Select(_ => new PreviewBoardViewModel(definition.Size)).ToArray();
}

public sealed class PreviewBoardViewModel(int size)
{
    public int Size { get; } = size;
    public IReadOnlyList<PreviewSquareViewModel> Squares { get; } = Enumerable.Range(0, size * size)
        .Select(_ => new PreviewSquareViewModel(size == 3 ? 32 : 11)).ToArray();
}

public sealed record PreviewSquareViewModel(double Size);
