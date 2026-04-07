using UnityEngine;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    public int index;
    public Player owner = Player.None;

    [SerializeField] Text label; // Texto "X" u "O" en la celda

    public void SetOwner(Player p)
    {
        owner = p;
        label.text = p == Player.Human ? "X" : "O";
        label.color = p == Player.Human
            ? new Color(0.2f, 0.6f, 1f)   // azul para humano
            : new Color(1f, 0.35f, 0.35f); // rojo para IA
    }

    public void Reset()
    {
        owner = Player.None;
        label.text = "";
    }

    public void OnClick() => GameManager.Instance.OnCellClicked(index);
}