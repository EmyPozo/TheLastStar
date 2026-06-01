using UnityEngine;

public class NuclearCore : MonoBehaviour
{
    [Header("Vida del Nucleo")]
    public int maxHealth = 200;
    public int currentHealth;

    [Header("Reparacion")]
    public float repairRate = 25f;
    public float repairCooldown = 0.5f;
    private float repairTimer = 0f;
    private bool isBeingRepaired = false;

    [Header("Deteccion del jugador")]
    public float repairRange = 2.5f;

    [Header("Sprites")]
    public Sprite normalSprite;
    public Sprite damagedSprite;
    private SpriteRenderer sr;

    private bool isDead = false;
    private bool victoryTriggered = false;
    private Transform player;
    private PlayerHealth playerHealth;

    public static event System.Action OnCoreDestroyed;

    void Awake()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<PlayerHealth>();
        }

        if (HUDManager.Instance != null)
            HUDManager.Instance.UpdateCore(1f);

        if (sr != null && normalSprite != null)
            sr.sprite = normalSprite;
    }

    void Update()
    {
        if (isDead) return;

        if (HUDManager.Instance != null)
            HUDManager.Instance.UpdateCore((float)currentHealth / maxHealth);

        float distToPlayer = player != null ?
            Vector2.Distance(transform.position, player.position) : 999f;

        bool playerNearby = distToPlayer <= repairRange;
        bool holdingF = Input.GetKey(KeyCode.F);

        if (playerNearby && holdingF && currentHealth < maxHealth)
        {
            isBeingRepaired = true;
            repairTimer += Time.deltaTime;

            if (repairTimer >= repairCooldown)
            {
                int healAmount = Mathf.RoundToInt(repairRate * repairCooldown);
                currentHealth = Mathf.Clamp(currentHealth + healAmount, 0, maxHealth);
                repairTimer = 0f;

                // Verificar victoria: nucleo al 100% y todas las oleadas completadas
                if (currentHealth >= maxHealth && !victoryTriggered)
                {
                    WaveSpawner spawner = FindObjectOfType<WaveSpawner>();
                    if (spawner != null && spawner.currentWaveIndex >= spawner.waves.Length)
                    {
                        victoryTriggered = true;
                        GameManager.Instance?.OnVictory();
                    }
                }
            }

            float repairProgress = (float)currentHealth / maxHealth;
            if (HUDManager.Instance != null)
            {
                HUDManager.Instance.ShowRepairBar(true);
                HUDManager.Instance.UpdateRepairProgress(repairProgress);
            }
        }
        else
        {
            if (isBeingRepaired)
            {
                isBeingRepaired = false;
                if (HUDManager.Instance != null)
                    HUDManager.Instance.ShowRepairBar(false);
            }
            repairTimer = 0f;
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (HUDManager.Instance != null)
            HUDManager.Instance.UpdateCore((float)currentHealth / maxHealth);

        if (sr != null && damagedSprite != null && normalSprite != null)
        {
            if (currentHealth < maxHealth * 0.5f)
                sr.sprite = damagedSprite;
            else
                sr.sprite = normalSprite;
        }

        if (currentHealth <= 0) CoreDestroyed();
    }

    void CoreDestroyed()
    {
        isDead = true;
        OnCoreDestroyed?.Invoke();
        GameManager.Instance?.OnPlayerDied();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, repairRange);
    }
}