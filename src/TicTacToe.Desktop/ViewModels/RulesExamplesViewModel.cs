namespace TicTacToe.Desktop.ViewModels;

public sealed class RulesExamplesViewModel : ObservableObject
{
    private int _selectedExampleIndex;

    public IReadOnlyList<RuleExampleViewModel> ClassicExamples { get; } =
    [
        new("Across", "Three Xs in one row.", Enumerable.Range(0, 9).Select(index => new RuleSquareViewModel(index / 3 == 0, 32)).ToArray()),
        new("Down", "Three Xs in one column.", Enumerable.Range(0, 9).Select(index => new RuleSquareViewModel(index % 3 == 1, 32)).ToArray()),
        new("Diagonal", "Three Xs along a diagonal.", Enumerable.Range(0, 9).Select(index => new RuleSquareViewModel(index / 3 == index % 3, 32)).ToArray()),
    ];

    private IReadOnlyList<RuleExampleViewModel> FourBoardsExamples { get; } =
    [
        new("Four in a row on one board", "The other three boards are empty.",
            Enumerable.Range(0, 4).Select(board => new RuleBoardViewModel(board + 1, 1, 0, wholeRow: true, showMarks: board == 0)).ToArray()),
        new("The same square on each board", "One position connects all four boards.",
            Enumerable.Range(0, 4).Select(board => new RuleBoardViewModel(board + 1, 1, 1)).ToArray()),
        new("A diagonal through the boards", "On each next board, move one square down in the same column.",
            Enumerable.Range(0, 4).Select(board => new RuleBoardViewModel(board + 1, board, 1)).ToArray()),
        new("A space diagonal", "On each next board, move one square down and one square right.",
            Enumerable.Range(0, 4).Select(board => new RuleBoardViewModel(board + 1, board, board)).ToArray()),
    ];

    public int SelectedExampleIndex
    {
        get => _selectedExampleIndex;
        set
        {
            int selectedIndex = Math.Clamp(value, 0, FourBoardsExamples.Count - 1);
            if (SetProperty(ref _selectedExampleIndex, selectedIndex))
            {
                OnPropertyChanged(nameof(IsOneBoardExample));
                OnPropertyChanged(nameof(IsSameSquareExample));
                OnPropertyChanged(nameof(IsDiagonalExample));
                OnPropertyChanged(nameof(IsSpaceDiagonalExample));
                OnPropertyChanged(nameof(CurrentExample));
            }
        }
    }

    public bool IsOneBoardExample
    {
        get => SelectedExampleIndex == 0;
        set { if (value) { SelectedExampleIndex = 0; } }
    }

    public bool IsSameSquareExample
    {
        get => SelectedExampleIndex == 1;
        set { if (value) { SelectedExampleIndex = 1; } }
    }

    public bool IsDiagonalExample
    {
        get => SelectedExampleIndex == 2;
        set { if (value) { SelectedExampleIndex = 2; } }
    }

    public bool IsSpaceDiagonalExample
    {
        get => SelectedExampleIndex == 3;
        set { if (value) { SelectedExampleIndex = 3; } }
    }

    public RuleExampleViewModel CurrentExample => FourBoardsExamples[SelectedExampleIndex];
}

public sealed class RuleExampleViewModel(string title, string description, IReadOnlyList<RuleSquareViewModel> squares)
{
    public RuleExampleViewModel(string title, string description, IReadOnlyList<RuleBoardViewModel> boards)
        : this(title, description, Array.Empty<RuleSquareViewModel>()) => Boards = boards;

    public string Title { get; } = title;

    public string Description { get; } = description;

    public IReadOnlyList<RuleSquareViewModel> Squares { get; } = squares;

    public IReadOnlyList<RuleBoardViewModel> Boards { get; } = [];

}

public sealed class RuleBoardViewModel(int board, int row, int column, bool wholeRow = false, bool showMarks = true)
{
    public string Title { get; } = $"Board {board}";

    public IReadOnlyList<RuleSquareViewModel> Squares { get; } = Enumerable.Range(0, 16)
        .Select(index => new RuleSquareViewModel(showMarks && (wholeRow ? index / 4 == row : index == (row * 4) + column), 24)).ToArray();
}

public sealed record RuleSquareViewModel(bool IsMarked, double CellSize = 20)
{
    public bool IsWinning => IsMarked;

    public double FontSize => CellSize * 0.75;

    public string Symbol => IsMarked ? "X" : string.Empty;
}
