using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject inGamePanel, endGamePanel, restartButton, creditsImage;
    public TextMeshProUGUI resultText;
    public bool isGameOver = false;

    private void Start()
    {
        isGameOver = false;
        endGamePanel.SetActive(false);
        creditsImage.SetActive(false);
        inGamePanel.SetActive(true);
    }

    public void ShowEndGame(bool playerWon)
    {
        isGameOver = true;
        endGamePanel.SetActive(true);
        if (playerWon == true)
        {
            resultText.text = "You Win!";
            restartButton.SetActive(false);
            Invoke(nameof(ShowCredits), 2);
        }
        else
        {
            resultText.text = "You Lose!";
            restartButton.SetActive(true);
        }
    }

    void ShowCredits()
    {
        creditsImage.SetActive(true);
    }

    public void RestartTheGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
