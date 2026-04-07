using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text turnText;
    public Text resultText;
    public GameObject resultPanel;

    public void UpdateTurnText(string msg) => turnText.text = msg;

    public void ShowResult(string msg)
    {
        resultPanel.SetActive(true);
        resultText.text = msg;
    }

    public void OnRestartButton()
    {
        resultPanel.SetActive(false);
        GameManager.Instance.StartGame();
    }
}