using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 30;
    public int currentHealth;

    [Header("Recompensas al morir")]
    public int scoreValue = 100;
    public GameObject deathEffect;

    private bool isDead = false;
    private EnemyAI ai;
    private Rigidbody2D rb;

    // Evento para notificar al DefenseDeployer
    public static event System.Action OnEnemyDied;

    void Awake()
    {
        currentHealth = maxHealth;
        ai = GetComponent<EnemyAI>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (currentHealth <= 0)
            currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        ai?.OnHurt();

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        isDead = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }

        if (ai != null) ai.enabled = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        ai?.OnDead();

        GameManager.Instance?.AddScore(scoreValue);

        // Notificar que un enemigo murio
        OnEnemyDied?.Invoke();

        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        Destroy(gameObject, 1.5f);
    }
}