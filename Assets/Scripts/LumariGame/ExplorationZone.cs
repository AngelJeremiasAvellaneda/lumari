using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Ponelo en cualquier GameObject con un BoxCollider (Is Trigger ON).
/// Detecta cuando el player entra UNA VEZ y lo marca como visitado.
/// El QuestManager lo registra automáticamente.
///
/// SETUP:
///   1. Creá un GameObject vacío en la zona que quieras detectar.
///   2. Añadile un BoxCollider → IS TRIGGER: ON.
///   3. Añadí este script.
///   4. Configurá el zoneName en el Inspector.
/// </summary>
public class ExplorationZone : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Nombre único de esta zona (debe coincidir con el nombre en QuestManager)")]
    public string zoneName = "Zona sin nombre";

    [Tooltip("Se activa TRUE cuando el jugador entra por primera vez")]
    public bool visited = false;

    [Header("Eventos")]
    [Tooltip("Se dispara una vez cuando el jugador entra")]
    public UnityEvent onFirstVisit;

    [Header("Audio")]
    public AudioClip visitSound;
    [Range(0, 1)] public float visitVolume = 0.6f;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        // Verificar collider trigger
        Collider col = GetComponent<Collider>();
        if (col == null || !col.isTrigger)
            Debug.LogWarning($"[ExplorationZone] '{zoneName}' necesita un Collider con Is Trigger = ON.");

        // Registrarse en el QuestManager
        QuestManager qm = FindFirstObjectByType<QuestManager>();
        if (qm != null)
            qm.RegisterZone(this);
    }

    void OnTriggerEnter(Collider other)
    {
        if (visited) return;
        if (!other.CompareTag("Player")) return;

        visited = true;
        onFirstVisit?.Invoke();

        if (visitSound != null)
            AudioSource.PlayClipAtPoint(visitSound,
                transform.position, visitVolume);

        // Notificar al QuestManager
        QuestManager qm = FindFirstObjectByType<QuestManager>();
        if (qm != null)
            qm.OnZoneVisited(zoneName);

        Debug.Log($"[ExplorationZone] Zona visitada: {zoneName}");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = visited
            ? new Color(0.2f, 1f, 0.3f, 0.3f)
            : new Color(1f, 0.8f, 0.1f, 0.2f);
        Collider col = GetComponent<Collider>();
        if (col != null)
            Gizmos.DrawCube(col.bounds.center, col.bounds.size);
    }
}
