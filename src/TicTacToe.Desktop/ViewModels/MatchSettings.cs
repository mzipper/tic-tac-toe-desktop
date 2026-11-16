using TicTacToe.Core;

namespace TicTacToe.Desktop.ViewModels;

internal sealed record MatchSettings(GameVariant Variant, bool AgainstComputer, Difficulty Difficulty, Mark HumanMark);
