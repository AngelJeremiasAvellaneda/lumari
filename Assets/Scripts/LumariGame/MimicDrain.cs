using UnityEngine;
using StarterAssets;

/// <summary>
/// Attach to the Mimic GameObject.
/// Cuando el Mimic persigue al player y una pata está suficientemente
/// cerca, drena su luz y notifica al ThirdPersonController para el audio.
/// </summary>
namespace MimicSpace
{
    public class MimicDrain : MonoBehaviour
    {
        [Header("Drain Settings")]
        [Tooltip("Distancia mínima de una pata al player para activar el drenaje")]
        public float legDrainDistance = 1.8f;

        [Tooltip("Porcentaje de luz drenada por segundo (ej: 2 = 2%/s)")]
        public float drainPerSecond = 2f;

        [Header("Referencias")]
        [Tooltip("Player transform. Vacío = auto-buscar por tag 'Player'.")]
        public Transform player;

        // ── privados ──────────────────────────────────────────────────────────
        PlayerLightHealth    _playerHealth;
        ThirdPersonController _playerController;
        AlertMessageUI        _alertUI;
        Movement             _movement;

        bool _wasDraining = false;

        // ─────────────────────────────────────────────────────────────────────
        void Start()
        {
            _movement = GetComponent<Movement>();

            if (player == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) player = go.transform;
            }

            if (player != null)
            {
                _playerHealth = player.GetComponentInChildren<PlayerLightHealth>()
                             ?? player.GetComponentInParent<PlayerLightHealth>();

                _playerController = player.GetComponentInChildren<ThirdPersonController>()
                                 ?? player.GetComponentInParent<ThirdPersonController>();
            }

            _alertUI = FindFirstObjectByType<AlertMessageUI>();

            if (_playerHealth == null)
                Debug.LogWarning("[MimicDrain] No se encontró PlayerLightHealth en el player.");

            if (_playerController == null)
                Debug.LogWarning("[MimicDrain] No se encontró ThirdPersonController en el player.");
        }

        void Update()
        {
            if (_playerHealth == null || player == null) return;

            // Solo drenar si está en modo chase
            bool chasing    = _movement != null && _movement.IsChasing;
            bool legIsClose = chasing && IsAnyLegClose();

            if (legIsClose)
            {
                // Drenar luz
                _playerHealth.Drain(drainPerSecond);

                // Notificar audio al empezar a drenar
                if (!_wasDraining)
                {
                    if (_playerController != null) _playerController.OnMimicDrainStart();
                    _alertUI?.ShowMimicDrainAlert();
                    _wasDraining = true;
                }
            }
            else
            {
                // Notificar audio al dejar de drenar
                if (_wasDraining)
                {
                    if (_playerController != null) _playerController.OnMimicDrainStop();
                    _wasDraining = false;
                }
            }
        }

        // ── helpers ───────────────────────────────────────────────────────────
        bool IsAnyLegClose()
        {
            LineRenderer[] legs = GetComponentsInChildren<LineRenderer>();
            foreach (LineRenderer leg in legs)
            {
                if (leg.positionCount < 2) continue;
                Vector3 tip = leg.GetPosition(leg.positionCount - 1);
                if (Vector3.Distance(tip, player.position) <= legDrainDistance)
                    return true;
            }
            return false;
        }

        void OnDestroy()
        {
            // Asegurar que el audio de drain se detenga si el Mimic es destruido
            if (_wasDraining)
                if (_playerController != null) _playerController.OnMimicDrainStop();
        }

        // ── gizmos ────────────────────────────────────────────────────────────
        void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying) return;

            Gizmos.color = _wasDraining
                ? new Color(1f, 0f, 0f, 0.8f)
                : new Color(1f, 0.3f, 0f, 0.25f);

            LineRenderer[] legs = GetComponentsInChildren<LineRenderer>();
            foreach (LineRenderer leg in legs)
            {
                if (leg.positionCount < 2) continue;
                Vector3 tip = leg.GetPosition(leg.positionCount - 1);
                Gizmos.DrawWireSphere(tip, legDrainDistance);
            }
        }
    }
}
