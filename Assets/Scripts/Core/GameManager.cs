using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Estado del juego")]
    public int score = 0;
    public bool isGameOver = false;

    public static event System.Action<int> OnScoreChanged;
    public static event System.Action OnGameOver;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        OnScoreChanged?.Invoke(score);
    }

    public void OnPlayerDied()
    {
        if (isGameOver) return;
        isGameOver = true;

        PlayerPrefs.SetInt("GameOver", 1);
        PlayerPrefs.SetInt("Victory", 0);
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.Save();

        OnGameOver?.Invoke();
        Invoke(nameof(LoadMainMenu), 3f);
    }

    public void OnVictory()
    {
        if (isGameOver) return;
        isGameOver = true;

        PlayerPrefs.SetInt("Victory", 1);
        PlayerPrefs.SetInt("GameOver", 0);
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.Save();

        Invoke(nameof(LoadMainMenu), 3f);
    }

    void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartGame()
    {
        isGameOver = false;
        score = 0;
        ReloadScene();
    }
}