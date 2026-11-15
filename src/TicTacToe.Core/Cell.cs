namespace TicTacToe.Core;

public readonly record struct Cell(int Layer, int Row, int Column);

public readonly record struct Move(Cell Cell, Mark Player);
