namespace TicTacToe.Desktop.ViewModels;

public sealed class RulesExamplesViewModel
{
    public RuleBoardViewModel SingleBoard { get; } = new(1, 1, 0, wholeRow: true);

    public IReadOnlyList<RuleSquareViewModel> ClassicRow { get; } = Enumerable.Range(0, 9)
        .Select(index => new RuleSquareViewModel(index < 3)).ToArray();

    public IReadOnlyList<RuleBoardViewModel> MatchingSquares { get; } = Enumerable.Range(0, 4)
        .Select(board => new RuleBoardViewModel(board + 1, 0, 0)).ToArray();

    public IReadOnlyList<RuleBoardViewModel> Diagonal { get; } = Enumerable.Range(0, 4)
        .Select(board => new RuleBoardViewModel(board + 1, board, board)).ToArray();
}

public sealed class RuleBoardViewModel(int board, int row, int column, bool wholeRow = false)
{
    public string Title { get; } = $"Board {board}";

    public IReadOnlyList<RuleSquareViewModel> Squares { get; } = Enumerable.Range(0, 16)
        .Select(index => new RuleSquareViewModel(wholeRow ? index / 4 == row : index == (row * 4) + column)).ToArray();
}

public sealed record RuleSquareViewModel(bool IsMarked)
{
    public string Symbol => IsMarked ? "X" : string.Empty;
}
