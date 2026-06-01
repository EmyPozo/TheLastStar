using UnityEngine;

public class DefenseDeployer : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject turretPrefab;
    public GameObject minePrefab;

    [Header("Limites")]
    public int maxTurrets = 3;
    public int maxMines = 5;

    [Header("Suelo")]
    public LayerMask groundLayer;

    private int currentTurrets = 0;
    private int currentMines = 0;

    // Kills para recompensas
    private int killCount = 0;
    private int killsForTurret = 10;
    private int killsForMine = 5;

    public static event System.Action<int, int, int, int> OnDefenseUpdated;

    void OnEnable()  { EnemyHealth.OnEnemyDied += OnEnemyKilled; }
    void OnDisable() { EnemyHealth.OnEnemyDied -= OnEnemyKilled; }

    void Start()
    {
        UpdateHUD();
    }

    void OnEnemyKilled()
    {
        killCount++;

        // Cada 5 kills recargar una mina
        if (killCount % killsForMine == 0)
        {
            currentMines = Mathf.Max(0, currentMines - 1);
            UpdateHUD();
        }

        // Cada 10 kills recargar una torreta
        if (killCount % killsForTurret == 0)
        {
            currentTurrets = Mathf.Max(0, currentTurrets - 1);
            UpdateHUD();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (currentTurrets < maxTurrets)
            {
                DeployTurret();
                UpdateHUD();
            }
            else
                Debug.Log("Maximo de torretas alcanzado");
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentMines < maxMines)
            {
                DeployMine();
                UpdateHUD();
            }
            else
                Debug.Log("Maximo de minas alcanzado");
        }
    }

    void DeployTurret()
    {
        if (turretPrefab == null) return;
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        float direction = sr != null && sr.flipX ? -2f : 2f;
        Vector3 spawnPos = new Vector3(transform.position.x + direction, transform.position.y - 0.5f, 0);
        Instantiate(turretPrefab, spawnPos, Quaternion.identity);
        currentTurrets++;
    }

    void DeployMine()
    {
        if (minePrefab == null) return;
        Vector3 spawnPos = new Vector3(transform.position.x, transform.position.y - 0.8f, 0);
        Instantiate(minePrefab, spawnPos, Quaternion.identity);
        currentMines++;
    }

    void UpdateHUD()
    {
        int turretsLeft = maxTurrets - currentTurrets;
        int minesLeft = maxMines - currentMines;
        HUDManager.Instance?.UpdateDefenseHUD(turretsLeft, maxTurrets, minesLeft, maxMines);
        OnDefenseUpdated?.Invoke(turretsLeft, maxTurrets, minesLeft, maxMines);
    }

    public void OnTurretDestroyed()
    {
        currentTurrets = Mathf.Max(0, currentTurrets - 1);
        UpdateHUD();
    }

    public void OnMineDestroyed()
    {
        currentMines = Mathf.Max(0, currentMines - 1);
        UpdateHUD();
    }
}