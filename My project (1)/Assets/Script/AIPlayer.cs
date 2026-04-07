using UnityEngine;
using System.Collections.Generic;

public enum Difficulty { Easy, Medium, Hard }

public class AIPlayer : MonoBehaviour
{
    public Difficulty difficulty = Difficulty.Hard;

    public int GetBestMove(Cell[] cells)
    {
        Player[] board = new Player[9];
        for (int i = 0; i < 9; i++) board[i] = cells[i].owner;

        return difficulty switch
        {
            Difficulty.Easy   => RandomMove(board),
            Difficulty.Medium => Random.value < 0.5f ? RandomMove(board) : MinimaxMove(board),
            _                 => MinimaxMove(board)
        };
    }

    int RandomMove(Player[] board)
    {
        var empty = new List<int>();
        for (int i = 0; i < 9; i++)
            if (board[i] == Player.None) empty.Add(i);
        return empty[Random.Range(0, empty.Count)];
    }

    int MinimaxMove(Player[] board)
    {
        int bestScore = int.MinValue, bestMove = -1;
        for (int i = 0; i < 9; i++)
        {
            if (board[i] != Player.None) continue;
            board[i] = Player.AI;
            int score = Minimax(board, false, int.MinValue, int.MaxValue);
            board[i] = Player.None;
            if (score > bestScore) { bestScore = score; bestMove = i; }
        }
        return bestMove;
    }

    int Minimax(Player[] board, bool isMaximizing, int alpha, int beta)
    {
        Player winner = CheckWinner(board);
        if (winner == Player.AI)    return 10;
        if (winner == Player.Human) return -10;
        if (IsFull(board))          return 0;

        int best = isMaximizing ? int.MinValue : int.MaxValue;
        Player current = isMaximizing ? Player.AI : Player.Human;

        for (int i = 0; i < 9; i++)
        {
            if (board[i] != Player.None) continue;
            board[i] = current;
            int score = Minimax(board, !isMaximizing, alpha, beta);
            board[i] = Player.None;

            if (isMaximizing) { best = Mathf.Max(best, score); alpha = Mathf.Max(alpha, score); }
            else              { best = Mathf.Min(best, score); beta  = Mathf.Min(beta,  score); }

            if (beta <= alpha) break; // poda alpha-beta
        }
        return best;
    }

    // Versión local para el array plano
    Player CheckWinner(Player[] b)
    {
        int[][] lines = {
            new[]{0,1,2},new[]{3,4,5},new[]{6,7,8},
            new[]{0,3,6},new[]{1,4,7},new[]{2,5,8},
            new[]{0,4,8},new[]{2,4,6}
        };
        foreach (var l in lines)
            if (b[l[0]] != Player.None && b[l[0]] == b[l[1]] && b[l[1]] == b[l[2]])
                return b[l[0]];
        return Player.None;
    }

    bool IsFull(Player[] b) { foreach (var c in b) if (c == Player.None) return false; return true; }
}