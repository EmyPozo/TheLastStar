using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;
    public float bulletSpeed = 15f;
    public int damage = 15;

    [Header("Deteccion")]
    public float detectionRange = 8f;
    public LayerMask enemyLayer;

    [Header("Instalacion")]
    public float installTime = 1.5f;
    private float installTimer = 0f;
    private bool isReady = false;

    [Header("Vida y Tiempo")]
    public int maxHealth = 50;
    private int currentHealth;
    public float lifetime = 5f;
    public GameObject destructionEffect;

    private float fireTimer = 0f;
    private Transform currentTarget;
    private SpriteRenderer sr;
    private bool isDead = false;

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.color = Color.yellow;
        currentHealth = maxHealth;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (isDead) return;

        if (!isReady)
        {
            installTimer += Time.deltaTime;
            if (installTimer >= installTime)
            {
                isReady = true;
                if (sr != null) sr.color = Color.white;
            }
            return;
        }

        fireTimer -= Time.deltaTime;
        FindTarget();

        if (currentTarget != null)
        {
            Vector2 dir = (currentTarget.position - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            if (firePoint != null)
                firePoint.rotation = Quaternion.Euler(0, 0, angle);

            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = fireRate;
            }
        }
    }

    void FindTarget()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position, detectionRange, enemyLayer);

        float closestDist = Mathf.Infinity;
        currentTarget = null;

        foreach (Collider2D col in enemies)
        {
            float dist = Vector2.Distance(transform.position, col.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                currentTarget = col.transform;
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = firePoint.right * bulletSpeed;

        Bullet b = bullet.GetComponent<Bullet>();
        if (b != null) b.damage = damage;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        if (sr != null) StartCoroutine(FlashRed());
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        isDead = true;
        if (destructionEffect != null)
            Instantiate(destructionEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    System.Collections.IEnumerator FlashRed()
    {
        if (sr == null) yield break;
        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = original;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}