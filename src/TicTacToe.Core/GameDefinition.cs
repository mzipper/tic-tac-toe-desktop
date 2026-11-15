using System.Collections.Immutable;

namespace TicTacToe.Core;

public sealed class GameDefinition
{
    public static GameDefinition Classic { get; } = new(GameVariant.Classic, 3, 1);

    public static GameDefinition Cube { get; } = new(GameVariant.Cube, 4, 4);

    private GameDefinition(GameVariant variant, int size, int layerCount)
    {
        Variant = variant;
        Size = size;
        LayerCount = layerCount;
        WinningLines = GenerateWinningLines();
    }

    public GameVariant Variant { get; }

    public int Size { get; }

    public int LayerCount { get; }

    public int CellCount => Size * Size * LayerCount;

    public ImmutableArray<ImmutableArray<Cell>> WinningLines { get; }

    public static GameDefinition For(GameVariant variant) => variant switch
    {
        GameVariant.Classic => Classic,
        GameVariant.Cube => Cube,
        _ => throw new ArgumentOutOfRangeException(nameof(variant)),
    };

    public bool Contains(Cell cell) =>
        cell.Layer >= 0 && cell.Layer < LayerCount &&
        cell.Row >= 0 && cell.Row < Size &&
        cell.Column >= 0 && cell.Column < Size;

    public int GetIndex(Cell cell)
    {
        if (!Contains(cell))
        {
            throw new ArgumentOutOfRangeException(nameof(cell));
        }

        return ((cell.Layer * Size) + cell.Row) * Size + cell.Column;
    }

    public Cell GetCell(int index)
    {
        if (index < 0 || index >= CellCount)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        return new Cell(index / (Size * Size), index / Size % Size, index % Size);
    }

    private ImmutableArray<ImmutableArray<Cell>> GenerateWinningLines()
    {
        var lines = ImmutableArray.CreateBuilder<ImmutableArray<Cell>>();
        for (int layerStep = -1; layerStep <= 1; layerStep++)
        {
            for (int rowStep = -1; rowStep <= 1; rowStep++)
            {
                for (int columnStep = -1; columnStep <= 1; columnStep++)
                {
                    // Keep one direction from each opposite pair; exclude the zero vector.
                    int firstStep = layerStep != 0 ? layerStep : rowStep != 0 ? rowStep : columnStep;
                    if (firstStep <= 0)
                    {
                        continue;
                    }

                    for (int index = 0; index < CellCount; index++)
                    {
                        Cell start = GetCell(index);
                        var end = new Cell(
                            start.Layer + ((Size - 1) * layerStep),
                            start.Row + ((Size - 1) * rowStep),
                            start.Column + ((Size - 1) * columnStep));
                        if (!Contains(end))
                        {
                            continue;
                        }

                        var line = ImmutableArray.CreateBuilder<Cell>(Size);
                        for (int offset = 0; offset < Size; offset++)
                        {
                            line.Add(new Cell(
                                start.Layer + (offset * layerStep),
                                start.Row + (offset * rowStep),
                                start.Column + (offset * columnStep)));
                        }

                        lines.Add(line.MoveToImmutable());
                    }
                }
            }
        }

        return lines.ToImmutable();
    }
}
