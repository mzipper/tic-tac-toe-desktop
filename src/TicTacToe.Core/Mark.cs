namespace TicTacToe.Core;

public enum Mark
{
    Empty,
    X,
    O,
}

public static class MarkExtensions
{
    public static Mark Opponent(this Mark mark) => mark switch
    {
        Mark.X => Mark.O,
        Mark.O => Mark.X,
        _ => throw new ArgumentOutOfRangeException(nameof(mark)),
    };
}
