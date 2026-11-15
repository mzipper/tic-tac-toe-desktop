using System.Collections.Immutable;
using TicTacToe.Core;

namespace TicTacToe.Desktop.ViewModels;

public sealed class BoardViewModel
{
    public BoardViewModel(GameDefinition definition, int layer, Action<Cell> play)
    {
        Size = definition.Size;
        Title = definition.Variant == GameVariant.Classic ? "THE BOARD" : $"LAYER {layer + 1:00}";
        Subtitle = $"{Size} × {Size}";
        Columns = Enumerable.Range(0, Size).Select(index => ((char)('A' + index)).ToString()).ToArray();
        Rows = Enumerable.Range(1, Size).Select(index => index.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        Cells = Enumerable.Range(0, Size * Size)
            .Select(index => new CellViewModel(new Cell(layer, index / Size, index % Size), play))
            .ToImmutableArray();
    }

    public int Size { get; }

    public string Title { get; }

    public string Subtitle { get; }

    public string[] Columns { get; }

    public string[] Rows { get; }

    public ImmutableArray<CellViewModel> Cells { get; }
}

public sealed class CellViewModel : ObservableObject
{
    private Mark _mark;
    private bool _isWinning;
    private bool _isLastMove;
    private bool _isAvailable;
    private double _cellSize = 64;

    public CellViewModel(Cell position, Action<Cell> play)
    {
        Position = position;
        PlayCommand = new RelayCommand(() => play(position));
    }

    public Cell Position { get; }

    public RelayCommand PlayCommand { get; }

    public string Symbol => _mark == Mark.Empty ? string.Empty : _mark.ToString();

    public bool IsX => _mark == Mark.X;

    public bool IsO => _mark == Mark.O;

    public bool IsWinning => _isWinning;

    public bool IsLastMove => _isLastMove;

    public bool IsAvailable => _isAvailable;

    public double CellSize
    {
        get => _cellSize;
        set
        {
            if (SetProperty(ref _cellSize, value))
            {
                OnPropertyChanged(nameof(MarkFontSize));
            }
        }
    }

    public double MarkFontSize => Math.Clamp(CellSize * 0.58, 20, 64);

    public string AccessibleName => $"Board {Position.Layer + 1}, column {(char)('A' + Position.Column)}, row {Position.Row + 1}: {(_mark == Mark.Empty ? "empty" : _mark.ToString())}{(_isWinning ? ", winning line" : _isLastMove ? ", last move" : string.Empty)}";

    public void Update(GameState state, bool isHumanTurn)
    {
        _mark = state[Position];
        _isWinning = state.WinningLines.Any(line => line.Contains(Position));
        _isLastMove = !state.Moves.IsEmpty && state.Moves[^1].Cell == Position;
        _isAvailable = _mark == Mark.Empty && isHumanTurn && !state.IsFinished;
        OnPropertyChanged(nameof(Symbol));
        OnPropertyChanged(nameof(IsX));
        OnPropertyChanged(nameof(IsO));
        OnPropertyChanged(nameof(IsWinning));
        OnPropertyChanged(nameof(IsLastMove));
        OnPropertyChanged(nameof(IsAvailable));
        OnPropertyChanged(nameof(AccessibleName));
    }
}
