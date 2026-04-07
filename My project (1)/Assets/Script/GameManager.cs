using UnityEngine;
using UnityEngine.UI;

public enum GameState { PlayerTurn, AITurn, GameOver }
public enum Player { None, Human, AI }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public BoardController board;
    public UIManager ui;
    public AIPlayer ai;

    public GameState state;
    public Player currentTurn = Player.Human;

    void Awake() => Instance = this;

    void Start() => StartGame();

    public void StartGame()
    {
        board.ResetBoard();
        currentTurn = Player.Human;
        state = GameState.PlayerTurn;
        ui.UpdateTurnText("Tu turno (X)");
    }

    public void OnCellClicked(int index)
    {
        if (state != GameState.PlayerTurn) return;
        if (!board.IsCellEmpty(index)) return;

        board.PlaceMark(index, Player.Human);
        CheckGameEnd();

        if (state == GameState.PlayerTurn)
        {
            state = GameState.AITurn;
            ui.UpdateTurnText("IA pensando...");
            Invoke(nameof(RunAITurn), 0.5f); // pequeña pausa dramática
        }
    }

    void RunAITurn()
    {
        int move = ai.GetBestMove(board.cells);
        board.PlaceMark(move, Player.AI);
        CheckGameEnd();

        if (state == GameState.AITurn)
        {
            state = GameState.PlayerTurn;
            ui.UpdateTurnText("Tu turno (X)");
        }
    }

    void CheckGameEnd()
    {
        Player winner = board.CheckWinner();
        if (winner != Player.None)
        {
            state = GameState.GameOver;
            string msg = winner == Player.Human ? "¡Ganaste! 🎉" : "Ganó la IA 🤖";
            ui.ShowResult(msg);
        }
        else if (board.IsBoardFull())
        {
            state = GameState.GameOver;
            ui.ShowResult("¡Empate! 🤝");
        }
    }
}