using UnityEngine;

public class Grenade : MonoBehaviour
{
    [Header("Explosion")]
    public int damage = 80;
    public float explosionRange = 4f;
    public float fuseTime = 2f;
    public GameObject explosionEffect;

    private float timer = 0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fuseTime) Explode();
    }

    void Explode()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position, explosionRange);

        foreach (Collider2D col in enemies)
        {
            EnemyHealth enemy = col.GetComponent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);
        }

        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(transform.position, explosionRange);
    }
}