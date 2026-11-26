using UnityEngine;

/// <summary>
/// Ponelo en el GameObject del texto "Presiona E" en el mundo.
/// - Siempre mira hacia la cámara principal (billboard).
/// - Animación de flotación arriba/abajo.
/// - Se activa/desactiva desde PickupItem.
/// </summary>
public class WorldPrompt : MonoBehaviour
{
    [Header("Flotación")]
    [Tooltip("Altura máxima de la animación de subida/bajada")]
    public float floatAmplitude = 0.15f;

    [Tooltip("Velocidad de la animación")]
    public float floatSpeed = 2f;

    [Header("Offset desde el objeto padre")]
    public Vector3 offset = new Vector3(0f, 1.8f, 0f);

    // ── privados ──────────────────────────────────────────────────────────────
    Camera   _cam;
    Vector3  _basePosition;

    void OnEnable()
    {
        _cam = Camera.main;
        _basePosition = transform.localPosition;
    }

    void LateUpdate()
    {
        // Billboard — mirar siempre hacia la cámara
        if (_cam != null)
        {
            transform.rotation = Quaternion.LookRotation(
                transform.position - _cam.transform.position);
        }

        // Flotación suave arriba/abajo
        float newY = _basePosition.y +
                     Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.localPosition = new Vector3(
            _basePosition.x, newY, _basePosition.z);
    }
}
