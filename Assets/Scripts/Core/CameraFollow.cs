
using UnityEngine;

/// <summary>
/// Camara que sigue al jugador suavemente en 2D.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target;

    [Header("Suavidad del seguimiento")]
    public float smoothSpeed = 5f;

    [Header("Offset de la camara")]
    public Vector3 offset = new Vector3(0f, 2f, -10f);

    [Header("Limites del mapa (opcional)")]
    public bool useBounds = false;
    public float minX, maxX, minY, maxY;

    void LateUpdate()
    {
        if (target == null) return;

        // Posicion deseada
        Vector3 desiredPosition = target.position + offset;

        // Aplicar limites si estan activados
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }

        // Seguimiento suave
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }
}
