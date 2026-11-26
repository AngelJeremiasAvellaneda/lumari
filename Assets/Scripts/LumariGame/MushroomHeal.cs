using UnityEngine;

/// <summary>
/// Attach to un prefab de hongo curativo.
///
/// SETUP:
///   1. Añadí este script al hongo.
///   2. Añadí un SphereCollider al hongo → IS TRIGGER: ON → ajustá el radio.
///   3. Asigná el tag "MushroomHeal" al hongo.
///   4. Opcionalmente asigná la Light del hongo al campo pulseLight.
///
/// El ThirdPersonController detecta OnTriggerEnter/Exit por tag "MushroomHeal"
/// y reproduce el audio. Este script maneja la curación y el efecto visual.
/// </summary>
public class MushroomHeal : MonoBehaviour
{
    [Header("Curación")]
    [Tooltip("Porcentaje de luz restaurada por segundo mientras el player está en rango")]
    public float healPerSecond = 5f;

    [Tooltip("Solo cura si la luz del player está por debajo de este valor (100 = siempre)")]
    [Range(0f, 100f)]
    public float healOnlyBelowLight = 99f;

    [Header("Visual")]
    [Tooltip("Light del hongo que pulsa cuando el player está cerca")]
    public Light pulseLight;

    [Tooltip("Intensidad base de la luz")]
    public float idleIntensity = 1f;

    [Tooltip("Intensidad máxima al pulsar cuando el player está en rango")]
    public float activeIntensity = 4f;

    [Tooltip("Velocidad del pulso")]
    public float pulseSpeed = 2f;

    // ── privados ──────────────────────────────────────────────────────────────
    PlayerLightHealth _playerHealth;
    bool              _playerInRange = false;
    float             _pulseTimer    = 0f;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col == null || !col.isTrigger)
            Debug.LogWarning($"[MushroomHeal] {gameObject.name} necesita un Collider con Is Trigger = ON.");

        if (!gameObject.CompareTag("MushroomHeal"))
            Debug.LogWarning($"[MushroomHeal] {gameObject.name} debería tener el tag 'MushroomHeal'.");

        if (pulseLight != null)
            pulseLight.intensity = idleIntensity;
    }

    void Update()
    {
        if (_playerInRange && _playerHealth != null &&
            _playerHealth.currentLight < healOnlyBelowLight)
        {
            _playerHealth.Heal(healPerSecond);
        }

        UpdatePulse();
    }

    // ── Trigger ───────────────────────────────────────────────────────────────
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        _playerHealth = other.GetComponentInChildren<PlayerLightHealth>()
                     ?? other.GetComponentInParent<PlayerLightHealth>();
        _playerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _playerInRange = false;
        _playerHealth  = null;
    }

    // ── helpers ───────────────────────────────────────────────────────────────
    void UpdatePulse()
    {
        if (pulseLight == null) return;

        if (_playerInRange)
        {
            _pulseTimer += Time.deltaTime * pulseSpeed;
            float t = (Mathf.Sin(_pulseTimer) + 1f) * 0.5f;
            pulseLight.intensity = Mathf.Lerp(idleIntensity, activeIntensity, t);
        }
        else
        {
            pulseLight.intensity = Mathf.Lerp(pulseLight.intensity, idleIntensity,
                                               Time.deltaTime * pulseSpeed);
            _pulseTimer = 0f;
        }
    }

    // ── gizmos ────────────────────────────────────────────────────────────────
    void OnDrawGizmosSelected()
    {
        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Gizmos.color = _playerInRange
            ? new Color(0.2f, 1f, 0.4f, 0.6f)
            : new Color(0.2f, 1f, 0.4f, 0.15f);
        Gizmos.DrawWireSphere(transform.position, col.bounds.extents.magnitude);
    }
}
