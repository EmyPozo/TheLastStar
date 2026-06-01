using UnityEngine;

public class ProximityMine : MonoBehaviour
{
    [Header("Explosion")]
    public int damage = 60;
    public float explosionRange = 3f;
    public GameObject explosionEffect;

    [Header("Armado")]
    public float armTime = 2f;
    private float armTimer = 0f;
    private bool isArmed = false;

    private SpriteRenderer sr;

    void Start()
{
    sr = GetComponentInChildren<SpriteRenderer>();
    if (sr != null) sr.color = Color.yellow;
}

    void Update()
    {
        if (!isArmed)
        {
            armTimer += Time.deltaTime;

            if (sr != null)
                sr.enabled = Mathf.Sin(Time.time * 10f) > 0;

            if (armTimer >= armTime)
            {
                isArmed = true;
                if (sr != null)
                {
                    sr.enabled = true;
                    sr.color = Color.red;
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isArmed) return;
        if (other.CompareTag("Player")) return;
        if (other.CompareTag("Bullet")) return;

        EnemyHealth enemy = other.GetComponent<EnemyHealth>();
        if (enemy != null) Explode();
    }

    void Explode()
    {
        // Dano en area
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position, explosionRange);

        foreach (Collider2D col in enemies)
        {
            EnemyHealth enemy = col.GetComponent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);
        }

        // Mostrar animacion de explosion
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRange);
    }
}
