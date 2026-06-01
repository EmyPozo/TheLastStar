using UnityEngine;

public class ImpactEffect : MonoBehaviour
{
    public float lifetime = 0.3f;
    public int particleCount = 5;
    public float particleSpeed = 3f;
    public Color particleColor = new Color(1f, 0.8f, 0.2f);

    void Start()
    {
        // Crear particulas simples
        for (int i = 0; i < particleCount; i++)
        {
            GameObject particle = new GameObject("Particle");
            particle.transform.position = transform.position;

            SpriteRenderer sr = particle.AddComponent<SpriteRenderer>();
            sr.color = particleColor;

            Rigidbody2D rb = particle.AddComponent<Rigidbody2D>();
            rb.gravityScale = 1f;
            Vector2 randomDir = Random.insideUnitCircle.normalized;
            rb.linearVelocity = randomDir * particleSpeed;

            Destroy(particle, lifetime);
        }

        Destroy(gameObject, lifetime);
    }
}
