namespace TicTacToe.Core;

public enum Difficulty
{
    Easy,
    Medium,
    Hard,
}

public interface IComputerOpponent
{
    Task<Cell?> ChooseMoveAsync(GameState state, Difficulty difficulty, CancellationToken cancellationToken = default);
}
