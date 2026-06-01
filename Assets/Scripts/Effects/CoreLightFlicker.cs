using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CoreLightFlicker : MonoBehaviour
{
    public Light2D light2D;
    public float minIntensity = 1.5f;
    public float maxIntensity = 2.5f;
    public float flickerSpeed = 2f;

    void Update()
    {
        if (light2D != null)
            light2D.intensity = Mathf.Lerp(minIntensity, maxIntensity, 
                Mathf.Sin(Time.time * flickerSpeed) * 0.5f + 0.5f);
    }
}
