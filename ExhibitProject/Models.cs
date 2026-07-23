namespace ExhibitProject;

public enum Player
{
    X,
    O
}

public enum GameOutcome
{
    None,
    X,
    O,
    Draw
}

public enum CellState {

    Empty,
    X,
    O
}

public class TicTacToeGameState
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public Player CurrentTurn { get; set; } = Player.X;

    public CellState[] Board { get; set; } = new CellState[9];

    public GameOutcome Outcome { get; set; } = GameOutcome.None;

    public int PlayerCount { get; set; } = 1;

    public Player AssignedPlayer { get; set; } = Player.X;

    public bool NeedsPlayer => Outcome == GameOutcome.None && PlayerCount < 2;
}

public record GameJoinResult(TicTacToeGameState Game, Player Player);

public record MoveRequest(int Position, Player Player);
