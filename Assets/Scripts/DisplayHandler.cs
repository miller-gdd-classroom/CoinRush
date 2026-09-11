using UnityEngine;
using TMPro;

public class DisplayHandler : MonoBehaviour
{
    [SerializeField] private GameObject MainMenuUI;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private GameObject GameOverUI;

    public void DisplayUI(bool mainMenu, bool gameOver)
    {
        MainMenuUI.SetActive(mainMenu);
        GameOverUI.SetActive(gameOver);
    }

    public void SetResultText(string txt)
    {
        resultText.text = txt;
    }
}
