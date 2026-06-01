using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private Vector3 originalPos;
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0.1f;

    void Awake()
    {
        Instance = this;
        originalPos = transform.localPosition;
    }

    void Update()
    {
        if (shakeDuration > 0)
        {
            transform.localPosition = new Vector3(
                originalPos.x + Random.Range(-shakeMagnitude, shakeMagnitude),
                originalPos.y + Random.Range(-shakeMagnitude, shakeMagnitude),
                -10f
            );
            shakeDuration -= Time.deltaTime;
        }
        else
        {
            shakeDuration = 0f;
            transform.localPosition = new Vector3(originalPos.x, originalPos.y, -10f);
        }
    }

    public void Shake(float duration = 0.2f, float magnitude = 0.15f)
    {
        originalPos = new Vector3(transform.localPosition.x, transform.localPosition.y, -10f);
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }
}