using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject mainMenuPanel;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Game Over")]
    public TextMeshProUGUI gameOverScoreText;

    [Header("Victoria")]
    public TextMeshProUGUI victoryScoreText;

    void Start()
    {
        if (PlayerPrefs.GetInt("Victory", 0) == 1)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(true);

            int score = PlayerPrefs.GetInt("FinalScore", 0);
            if (victoryScoreText != null)
                victoryScoreText.text = "SCORE: " + score;

            PlayerPrefs.SetInt("Victory", 0);
        }
        else if (PlayerPrefs.GetInt("GameOver", 0) == 1)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(true);

            int score = PlayerPrefs.GetInt("FinalScore", 0);
            if (gameOverScoreText != null)
                gameOverScoreText.text = "SCORE: " + score;

            PlayerPrefs.SetInt("GameOver", 0);
        }
        else
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
        }
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("GameOver", 0);
        PlayerPrefs.SetInt("Victory", 0);
        SceneManager.LoadScene("SampleScene");
    }

    public void RestartGame()
    {
        PlayerPrefs.SetInt("GameOver", 0);
        PlayerPrefs.SetInt("Victory", 0);
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}