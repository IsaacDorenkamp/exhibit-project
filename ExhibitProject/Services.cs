using System.Collections.Concurrent;

namespace ExhibitProject;

public sealed class TicTacToeGameStore
{
    private readonly ConcurrentDictionary<Guid, TicTacToeGameState> _games = new();

    public TicTacToeGameState CreateGame()
    {
        var game = new TicTacToeGameState();
        _games[game.Id] = game;
        return game;
    }

    public GameJoinResult GetOrCreateWaitingGame()
    {
        var waitingGame = _games.Values.FirstOrDefault(game => game.NeedsPlayer);

        if (waitingGame is not null)
        {
            waitingGame.PlayerCount = 2;
            waitingGame.AssignedPlayer = Player.O;
            return new GameJoinResult(waitingGame, Player.O);
        }

        var game = CreateGame();
        game.AssignedPlayer = Player.X;
        return new GameJoinResult(game, Player.X);
    }

    public IEnumerable<TicTacToeGameState> GetAllGames() => _games.Values;

    public TicTacToeGameState? GetGame(Guid id) => _games.TryGetValue(id, out var game) ? game : null;

    public bool TryMakeMove(Guid id, int position, Player player, out TicTacToeGameState? game, out string? error)
    {
        game = null;
        error = null;

        if (!_games.TryGetValue(id, out var existingGame))
        {
            error = "Game not found.";
            return false;
        }

        if (existingGame.Outcome != GameOutcome.None)
        {
            error = "The game has already ended.";
            return false;
        }

        if (player != existingGame.CurrentTurn)
        {
            error = "It is not your turn.";
            return false;
        }

        if (position < 0 || position >= existingGame.Board.Length)
        {
            error = "Position must be between 0 and 8.";
            return false;
        }

        if (existingGame.Board[position] != CellState.Empty)
        {
            error = "That position is already taken.";
            return false;
        }

        existingGame.Board[position] = player == Player.X ? CellState.X : CellState.O;
        existingGame.Outcome = TicTacToeService.GetGameOutcome(existingGame.Board, 3, 3, 3);

        if (existingGame.Outcome == GameOutcome.None)
        {
            existingGame.CurrentTurn = existingGame.CurrentTurn == Player.X ? Player.O : Player.X;
        }

        game = existingGame;
        return true;
    }
}

public static class TicTacToeService
{
    public static GameOutcome HasWinner(CellState[] board)
    {
        return GetGameOutcome(board, 3, 3, 3);
    }

    public static GameOutcome GetGameOutcome(CellState[] board, int rows, int columns, int lineLength)
    {
        if (board is null)
        {
            throw new ArgumentNullException(nameof(board));
        }

        if (rows <= 0 || columns <= 0)
        {
            throw new ArgumentOutOfRangeException("Rows and columns must be greater than zero.");
        }

        if (lineLength <= 1 || lineLength > Math.Max(rows, columns))
        {
            throw new ArgumentOutOfRangeException(nameof(lineLength), "The line length must be at least 2 and no larger than the board dimensions.");
        }

        if (board.Length != rows * columns)
        {
            throw new ArgumentException("The board size does not match the provided rows and columns.", nameof(board));
        }

        var directions = new (int RowDelta, int ColumnDelta)[]
        {
            (0, 1),
            (1, 0),
            (1, 1),
            (1, -1)
        };

        for (var index = 0; index < board.Length; index++)
        {
            if (board[index] == CellState.Empty)
            {
                continue;
            }

            var row = index / columns;
            var column = index % columns;

            foreach (var direction in directions)
            {
                if (CanFormLine(board, rows, columns, row, column, direction.RowDelta, direction.ColumnDelta, lineLength, board[index]))
                {
                    return board[index] == CellState.X ? GameOutcome.X : GameOutcome.O;
                }
            }
        }

        if (board.All(cell => cell != CellState.Empty))
        {
            return GameOutcome.Draw;
        }

        return GameOutcome.None;
    }

    private static bool CanFormLine(
        CellState[] board,
        int rows,
        int columns,
        int row,
        int column,
        int rowDelta,
        int columnDelta,
        int lineLength,
        CellState expected)
    {
        if (rowDelta == 0 && columnDelta == 1 && column + lineLength - 1 >= columns)
        {
            return false;
        }

        if (rowDelta == 1 && columnDelta == 0 && row + lineLength - 1 >= rows)
        {
            return false;
        }

        if (rowDelta == 1 && columnDelta == 1 && (row + lineLength - 1 >= rows || column + lineLength - 1 >= columns))
        {
            return false;
        }

        if (rowDelta == 1 && columnDelta == -1 && (row + lineLength - 1 >= rows || column - lineLength + 1 < 0))
        {
            return false;
        }

        for (var offset = 1; offset < lineLength; offset++)
        {
            var nextRow = row + rowDelta * offset;
            var nextColumn = column + columnDelta * offset;

            if (nextRow < 0 || nextRow >= rows || nextColumn < 0 || nextColumn >= columns)
            {
                return false;
            }

            if (board[nextRow * columns + nextColumn] != expected)
            {
                return false;
            }
        }

        return true;
    }
}
