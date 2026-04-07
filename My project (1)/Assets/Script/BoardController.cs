using UnityEngine;

public class BoardController : MonoBehaviour
{
    public Cell[] cells; // 9 celdas asignadas desde el Inspector

    // Líneas ganadoras: índices del tablero
    static int[][] winLines = {
        new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8}, // filas
        new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8}, // columnas
        new[]{0,4,8}, new[]{2,4,6}                 // diagonales
    };

    public void ResetBoard()
    {
        foreach (var c in cells) c.Reset();
    }

    public bool IsCellEmpty(int i) => cells[i].owner == Player.None;
    public bool IsBoardFull()
    {
        foreach (var c in cells)
            if (c.owner == Player.None) return false;
        return true;
    }

    public void PlaceMark(int i, Player p) => cells[i].SetOwner(p);

    public Player CheckWinner()
    {
        foreach (var line in winLines)
        {
            var a = cells[line[0]].owner;
            if (a != Player.None && a == cells[line[1]].owner && a == cells[line[2]].owner)
                return a;
        }
        return Player.None;
    }

    // Para la IA: snapshot del estado del tablero
    public Player[] GetState()
    {
        Player[] state = new Player[9];
        for (int i = 0; i < 9; i++) state[i] = cells[i].owner;
        return state;
    }
}