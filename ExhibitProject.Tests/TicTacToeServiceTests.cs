using Xunit;

namespace ExhibitProject.Tests;

public class TicTacToeServiceTests
{
    [Fact]
    public void HasWinner_ReturnsX_WhenHorizontalLineExists()
    {
        var board = new[]
        {
            CellState.X, CellState.X, CellState.X,
            CellState.Empty, CellState.O, CellState.Empty,
            CellState.Empty, CellState.Empty, CellState.O
        };

        var outcome = TicTacToeService.HasWinner(board);

        Assert.Equal(GameOutcome.X, outcome);
    }

    [Fact]
    public void HasWinner_ReturnsO_WhenDiagonalLineExists()
    {
        var board = new[]
        {
            CellState.O, CellState.X, CellState.X,
            CellState.Empty, CellState.O, CellState.Empty,
            CellState.X, CellState.Empty, CellState.O
        };

        var outcome = TicTacToeService.HasWinner(board);

        Assert.Equal(GameOutcome.O, outcome);
    }

    [Fact]
    public void HasWinner_ReturnsDraw_WhenBoardIsFullAndNoWinnerExists()
    {
        var board = new[]
        {
            CellState.X, CellState.O, CellState.X,
            CellState.X, CellState.O, CellState.O,
            CellState.O, CellState.X, CellState.X
        };

        var outcome = TicTacToeService.HasWinner(board);

        Assert.Equal(GameOutcome.Draw, outcome);
    }

    [Fact]
    public void HasWinner_ReturnsNone_WhenGameIsStillInProgress()
    {
        var board = new[]
        {
            CellState.X, CellState.Empty, CellState.Empty,
            CellState.Empty, CellState.O, CellState.Empty,
            CellState.Empty, CellState.Empty, CellState.Empty
        };

        var outcome = TicTacToeService.HasWinner(board);

        Assert.Equal(GameOutcome.None, outcome);
    }

    [Fact]
    public void GetGameOutcome_ReturnsWinner_OnLargerBoard()
    {
        var board = new[]
        {
            CellState.X, CellState.X, CellState.X, CellState.X,
            CellState.Empty, CellState.O, CellState.O, CellState.Empty,
            CellState.Empty, CellState.Empty, CellState.Empty, CellState.Empty,
            CellState.Empty, CellState.Empty, CellState.Empty, CellState.Empty
        };

        var outcome = TicTacToeService.GetGameOutcome(board, 4, 4, 4);

        Assert.Equal(GameOutcome.X, outcome);
    }

    [Fact]
    public void GetOrCreateWaitingGame_ReturnsExistingWaitingGame_AsPlayerO()
    {
        var store = new TicTacToeGameStore();
        var waitingGame = store.CreateGame();

        var joinResult = store.GetOrCreateWaitingGame();

        Assert.Equal(Player.O, joinResult.Player);
        Assert.Equal(waitingGame.Id, joinResult.Game.Id);
        Assert.Equal(2, joinResult.Game.PlayerCount);
        Assert.Equal(Player.O, joinResult.Game.AssignedPlayer);
    }

    [Fact]
    public void GetOrCreateWaitingGame_CreatesNewGame_WhenNoWaitingGameExists()
    {
        var store = new TicTacToeGameStore();

        var joinResult = store.GetOrCreateWaitingGame();

        Assert.Equal(Player.X, joinResult.Player);
        Assert.Equal(Player.X, joinResult.Game.AssignedPlayer);
        Assert.Equal(1, joinResult.Game.PlayerCount);
        Assert.NotEqual(Guid.Empty, joinResult.Game.Id);
    }

    [Fact]
    public void TryMakeMove_ReturnsFalse_WhenGameDoesNotExist()
    {
        var store = new TicTacToeGameStore();

        var result = store.TryMakeMove(Guid.NewGuid(), 0, Player.X, out var game, out var error);

        Assert.False(result);
        Assert.Null(game);
        Assert.Equal("Game not found.", error);
    }

    [Fact]
    public void TryMakeMove_ReturnsFalse_WhenGameHasAlreadyEnded()
    {
        var store = new TicTacToeGameStore();
        var game = store.CreateGame();
        game.Outcome = GameOutcome.X;

        var result = store.TryMakeMove(game.Id, 0, Player.X, out var updatedGame, out var error);

        Assert.False(result);
        Assert.Null(updatedGame);
        Assert.Equal("The game has already ended.", error);
    }

    [Fact]
    public void TryMakeMove_ReturnsFalse_WhenWrongPlayerTriesToMove()
    {
        var store = new TicTacToeGameStore();
        var game = store.CreateGame();

        var result = store.TryMakeMove(game.Id, 0, Player.O, out var updatedGame, out var error);

        Assert.False(result);
        Assert.Null(updatedGame);
        Assert.Equal("It is not your turn.", error);
    }

    [Fact]
    public void TryMakeMove_ReturnsFalse_WhenPositionIsOutOfRange()
    {
        var store = new TicTacToeGameStore();
        var game = store.CreateGame();

        var result = store.TryMakeMove(game.Id, 9, Player.X, out var updatedGame, out var error);

        Assert.False(result);
        Assert.Null(updatedGame);
        Assert.Equal("Position must be between 0 and 8.", error);
    }

    [Fact]
    public void TryMakeMove_ReturnsFalse_WhenPositionIsAlreadyTaken()
    {
        var store = new TicTacToeGameStore();
        var game = store.CreateGame();
        game.Board[0] = CellState.X;

        var result = store.TryMakeMove(game.Id, 0, Player.X, out var updatedGame, out var error);

        Assert.False(result);
        Assert.Null(updatedGame);
        Assert.Equal("That position is already taken.", error);
    }

    [Fact]
    public void TryMakeMove_UpdatesBoardAndSwitchesTurn_OnValidMove()
    {
        var store = new TicTacToeGameStore();
        var game = store.CreateGame();

        var result = store.TryMakeMove(game.Id, 0, Player.X, out var updatedGame, out var error);

        Assert.True(result);
        Assert.Null(error);
        Assert.NotNull(updatedGame);
        Assert.Equal(CellState.X, updatedGame.Board[0]);
        Assert.Equal(Player.O, updatedGame.CurrentTurn);
        Assert.Equal(GameOutcome.None, updatedGame.Outcome);
    }

    [Fact]
    public void TryMakeMove_SetsOutcome_WhenWinningMoveIsMade()
    {
        var store = new TicTacToeGameStore();
        var game = store.CreateGame();
        game.Board = new[]
        {
            CellState.X, CellState.X, CellState.Empty,
            CellState.O, CellState.O, CellState.Empty,
            CellState.Empty, CellState.Empty, CellState.Empty
        };

        var result = store.TryMakeMove(game.Id, 2, Player.X, out var updatedGame, out var error);

        Assert.True(result);
        Assert.Null(error);
        Assert.NotNull(updatedGame);
        Assert.Equal(GameOutcome.X, updatedGame!.Outcome);
        Assert.Equal(Player.X, updatedGame.CurrentTurn);
    }
}
