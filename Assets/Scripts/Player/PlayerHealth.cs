using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Invencibilidad temporal al recibir dano")]
    public float invincibilityTime = 1.5f;
    public float invincibilityTimer = 0f;

    [Header("Audio")]
    public AudioClip hurtSFX;
    private AudioSource audioSource;

    [Header("Knockback al recibir dano")]
    public float knockbackForce = 8f;

    [Header("Feedback")]
    public SpriteRenderer spriteRenderer;
    public Color hitColor = Color.red;

    private Color originalColor;
    private bool isDead = false;
    private Rigidbody2D rb;

    public static event System.Action<int, int> OnHealthChanged;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void Update()
    {
        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= Time.deltaTime;
            if (spriteRenderer != null)
                spriteRenderer.enabled = Mathf.Sin(Time.time * 20f) > 0;
        }
        else
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = true;
        }
    }

    public void TakeDamage(int amount, Transform attacker = null)
    {
        if (isDead || invincibilityTimer > 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        invincibilityTimer = invincibilityTime;
        CameraShake.Instance?.Shake(0.2f, 0.15f);

        if (hurtSFX != null) audioSource.PlayOneShot(hurtSFX, 0.8f);

        if (rb != null && attacker != null)
        {
            Vector2 knockDir = (transform.position - attacker.position).normalized;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(knockDir * knockbackForce, ForceMode2D.Impulse);
        }

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0) Die();
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    void Die()
    {
        isDead = true;
        GameManager.Instance?.OnPlayerDied();
        Destroy(gameObject, 1f);
    }
}