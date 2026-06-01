using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("Referencias - arrastra desde el Inspector")]
    public Image healthBarFill;
    public Image coreBarFill;
    public Image repairBarFill;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI countdownText;
    public GameObject repairBarGO;
    public TextMeshProUGUI coreText;

    [Header("Defensas")]
    public TextMeshProUGUI turretText;
    public TextMeshProUGUI mineText;

    private NuclearCore nuclearCore;
    private PlayerHealth playerHealth;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        nuclearCore = FindObjectOfType<NuclearCore>();
        playerHealth = FindObjectOfType<PlayerHealth>();
        UpdateDefenseHUD(3, 3, 5, 5);
    }

    void Update()
    {
        if (nuclearCore == null)
            nuclearCore = FindObjectOfType<NuclearCore>();
        if (playerHealth == null)
            playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth != null && healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)playerHealth.currentHealth / playerHealth.maxHealth;
            if (healthText != null)
                healthText.text = playerHealth.currentHealth + " / " + playerHealth.maxHealth;
        }

        if (nuclearCore != null && coreBarFill != null)
            coreBarFill.fillAmount = (float)nuclearCore.currentHealth / nuclearCore.maxHealth;

        if (nuclearCore != null && coreText != null)
            coreText.text = nuclearCore.currentHealth + " / " + nuclearCore.maxHealth;
    }

    public void UpdateDefenseHUD(int turretsLeft, int turretsMax, int minesLeft, int minesMax)
    {
        if (turretText != null)
            turretText.text = "Torretas: " + turretsLeft + " / " + turretsMax;
        if (mineText != null)
            mineText.text = "Minas: " + minesLeft + " / " + minesMax;
    }

    public void ShowRepairBar(bool show)
    {
        if (repairBarGO != null) repairBarGO.SetActive(show);
    }

    public void UpdateRepairProgress(float progress)
    {
        if (repairBarFill != null) repairBarFill.fillAmount = Mathf.Clamp01(progress);
    }

    public void UpdateCore(float fillAmount)
    {
        if (coreBarFill != null) coreBarFill.fillAmount = Mathf.Clamp01(fillAmount);
    }

    public void UpdateAmmo(int current, int max) { }

    void OnEnable()
    {
        WaveSpawner.OnWaveChanged       += UpdateWave;
        WaveSpawner.OnCountdownChanged  += UpdateCountdown;
        GameManager.OnScoreChanged      += UpdateScore;
        DefenseDeployer.OnDefenseUpdated += UpdateDefenseHUD;
    }

    void OnDisable()
    {
        WaveSpawner.OnWaveChanged       -= UpdateWave;
        WaveSpawner.OnCountdownChanged  -= UpdateCountdown;
        GameManager.OnScoreChanged      -= UpdateScore;
        DefenseDeployer.OnDefenseUpdated -= UpdateDefenseHUD;
    }

    void UpdateWave(int current, int total)
    {
        if (waveText != null) waveText.text = "OLEADA  " + current + " / " + total;
        if (countdownText != null) countdownText.text = "";
    }

    void UpdateCountdown(float seconds)
    {
        if (countdownText != null)
            countdownText.text = "Proxima oleada en: " + Mathf.CeilToInt(seconds) + "s";
    }

    void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = "SCORE  " + score;
    }
}