using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    public float duration = 1.3f;
    public AudioClip explosionSFX;

    void Start()
    {
        AudioSource audio = gameObject.AddComponent<AudioSource>();
        if (explosionSFX != null)
            audio.PlayOneShot(explosionSFX, 1f);

        Destroy(gameObject, duration);
    }
}