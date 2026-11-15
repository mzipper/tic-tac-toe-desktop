using System.Diagnostics;
using System.Numerics;

namespace TicTacToe.Core;

public sealed class ComputerOpponent : IComputerOpponent
{
    public Task<Cell?> ChooseMoveAsync(GameState state, Difficulty difficulty, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (!Enum.IsDefined(difficulty))
        {
            throw new ArgumentOutOfRangeException(nameof(difficulty));
        }

        return Task.Run(() => ChooseMove(state, difficulty, cancellationToken), cancellationToken);
    }

    private static Cell? ChooseMove(GameState state, Difficulty difficulty, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Cell[] legalMoves = state.GetLegalMoves().ToArray();
        if (legalMoves.Length == 0)
        {
            return null;
        }

        if (difficulty == Difficulty.Easy)
        {
            return legalMoves[Random.Shared.Next(legalMoves.Length)];
        }

        var search = new Search(state, difficulty, cancellationToken);
        return state.Definition.GetCell(search.FindBestMove());
    }

    private sealed class Search
    {
        private const int WinScore = 1_000_000;
        private static readonly int[] LineWeights = [0, 2, 16, 150, 12_000];
        private readonly GameDefinition _definition;
        private readonly ulong[] _lines;
        private readonly ulong _allCells;
        private readonly ulong _mine;
        private readonly ulong _theirs;
        private readonly Difficulty _difficulty;
        private readonly CancellationToken _cancellationToken;
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private int _nodes;

        public Search(GameState state, Difficulty difficulty, CancellationToken cancellationToken)
        {
            _definition = state.Definition;
            _difficulty = difficulty;
            _cancellationToken = cancellationToken;
            _allCells = _definition.CellCount == 64 ? ulong.MaxValue : (1UL << _definition.CellCount) - 1;
            _lines = _definition.WinningLines
                .Select(line => line.Aggregate(0UL, (mask, cell) => mask | (1UL << _definition.GetIndex(cell))))
                .ToArray();
            for (int index = 0; index < state.Cells.Length; index++)
            {
                if (state.Cells[index] == state.CurrentPlayer)
                {
                    _mine |= 1UL << index;
                }
                else if (state.Cells[index] == state.CurrentPlayer.Opponent())
                {
                    _theirs |= 1UL << index;
                }
            }
        }

        public int FindBestMove()
        {
            int[] candidates = OrderMoves(_mine, _theirs);
            foreach (int candidate in candidates)
            {
                if (HasWin(_mine | (1UL << candidate)))
                {
                    return candidate;
                }
            }

            foreach (int candidate in candidates)
            {
                if (HasWin(_theirs | (1UL << candidate)))
                {
                    return candidate;
                }
            }

            int bestMove = candidates[0];
            int remaining = _definition.CellCount - BitOperations.PopCount(_mine | _theirs);
            int maxDepth = _definition.Variant == GameVariant.Classic && _difficulty == Difficulty.Hard
                ? remaining
                : _difficulty == Difficulty.Hard ? 5 : 2;

            try
            {
                for (int depth = 1; depth <= maxDepth; depth++)
                {
                    int iterationBest = bestMove;
                    int bestScore = -WinScore;
                    foreach (int candidate in candidates.OrderByDescending(candidate => candidate == bestMove))
                    {
                        CheckBudget();
                        int score = -Negamax(_theirs, _mine | (1UL << candidate), depth - 1, -WinScore, -bestScore, 1);
                        if (score > bestScore)
                        {
                            bestScore = score;
                            iterationBest = candidate;
                        }
                    }

                    bestMove = iterationBest;
                    if (bestScore > WinScore / 2)
                    {
                        break;
                    }
                }
            }
            catch (SearchBudgetExceededException)
            {
                // Keep the best result from the last fully completed depth.
            }

            _cancellationToken.ThrowIfCancellationRequested();
            return bestMove;
        }

        private int Negamax(ulong mine, ulong theirs, int depth, int alpha, int beta, int ply)
        {
            CheckBudget();
            if (HasWin(theirs))
            {
                return -WinScore + ply;
            }

            if ((mine | theirs) == _allCells)
            {
                return 0;
            }

            if (depth == 0)
            {
                return Evaluate(mine, theirs);
            }

            int best = -WinScore;
            foreach (int candidate in OrderMoves(mine, theirs))
            {
                int score = -Negamax(theirs, mine | (1UL << candidate), depth - 1, -beta, -alpha, ply + 1);
                best = Math.Max(best, score);
                alpha = Math.Max(alpha, score);
                if (alpha >= beta)
                {
                    break;
                }
            }

            return best;
        }

        private bool HasWin(ulong occupied) => _lines.Any(line => (occupied & line) == line);

        private int Evaluate(ulong mine, ulong theirs)
        {
            int score = 0;
            foreach (ulong line in _lines)
            {
                int myCount = BitOperations.PopCount(mine & line);
                int theirCount = BitOperations.PopCount(theirs & line);
                if (theirCount == 0)
                {
                    score += LineWeights[myCount];
                }

                if (myCount == 0)
                {
                    score -= LineWeights[theirCount];
                }
            }

            return score;
        }

        private int[] OrderMoves(ulong mine, ulong theirs)
        {
            ulong available = _allCells & ~(mine | theirs);
            var moves = new List<(int Index, int Score)>();
            while (available != 0)
            {
                int index = BitOperations.TrailingZeroCount(available);
                ulong bit = 1UL << index;
                available &= available - 1;
                int score = 0;
                foreach (ulong line in _lines)
                {
                    if ((line & bit) == 0)
                    {
                        continue;
                    }

                    if ((theirs & line) == 0)
                    {
                        score += LineWeights[BitOperations.PopCount(mine & line) + 1];
                    }

                    if ((mine & line) == 0)
                    {
                        score += LineWeights[BitOperations.PopCount(theirs & line) + 1];
                    }
                }

                moves.Add((index, score));
            }

            return moves.OrderByDescending(move => move.Score).ThenBy(move => move.Index).Select(move => move.Index).ToArray();
        }

        private void CheckBudget()
        {
            _cancellationToken.ThrowIfCancellationRequested();
            _nodes++;
            // Classic Hard always completes the full search; cube play is deliberately bounded.
            if (_definition.Variant == GameVariant.Cube &&
                (_nodes > 150_000 || _clock.ElapsedMilliseconds > (_difficulty == Difficulty.Hard ? 650 : 180)))
            {
                throw new SearchBudgetExceededException();
            }
        }
    }

    private sealed class SearchBudgetExceededException : Exception;
}
