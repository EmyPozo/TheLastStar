using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public int damage = 35;
    public float lifetime = 3f;
    public GameObject impactEffect;
    public GameObject bloodEffect;

    void Start()
    {
        Destroy(gameObject, lifetime);
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Hit(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        Hit(col.gameObject);
    }

    void Hit(GameObject obj)
    {
        if (obj.CompareTag("Player")) return;
        if (obj.CompareTag("Bullet")) return;

        EnemyHealth enemy = obj.GetComponent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);

            // Sangre aparece en el enemigo
            if (bloodEffect != null)
                Instantiate(bloodEffect, obj.transform.position, Quaternion.identity);

            // Impacto aparece donde chocó la bala
            if (impactEffect != null)
                Instantiate(impactEffect, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}