using UnityEngine;
using TMPro;

/// <summary>
/// Ponelo en cada prefab de item en el mundo (hongo rojo, cristal, etc).
///
/// SETUP del prefab de item en el mundo:
///   1. Modelo 3D del hongo/cristal
///   2. SphereCollider → Is Trigger: ON (radio de detección, ej: 2)
///   3. Este script
///   4. Un canvas 3D hijo con texto "Presiona E" (asignarlo a interactPrompt)
/// </summary>
public class PickupItem : MonoBehaviour
{
    [Header("Datos del item")]
    public ItemData itemData;

    [Header("UI de interacción")]
    [Tooltip("GameObject con el texto 'Presiona E' — se activa cuando el player está cerca")]
    public GameObject interactPrompt;

    [Header("Radio de interacción")]
    public float interactRadius = 2f;

    // ── privados ──────────────────────────────────────────────────────────────
    bool   _playerInRange = false;
    PlayerInventory _inventory;

    public bool CanCollect => _playerInRange && _inventory != null && _inventory.isActiveAndEnabled && itemData != null;

    void Start()
    {
        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        // Buscar player en el collider o en sus padres
        if (!other.CompareTag("Player") &&
            (other.transform.root == null ||
             !other.transform.root.CompareTag("Player"))) return;

        Transform playerRoot = other.CompareTag("Player")
            ? other.transform
            : other.transform.root;

        _playerInRange = true;
        _inventory = playerRoot.GetComponentInChildren<PlayerInventory>()
                  ?? playerRoot.GetComponentInParent<PlayerInventory>();

        if (interactPrompt != null) interactPrompt.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player") &&
            (other.transform.root == null ||
             !other.transform.root.CompareTag("Player"))) return;

        _playerInRange = false;
        _inventory = null;
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f || !CanCollect) return;

#if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current?.eKey.wasPressedThisFrame == true)
#else
        if (Input.GetKeyDown(KeyCode.E))
#endif
        {
            TryPickup();
        }
    }

    void TryPickup()
    {
        if (_inventory.AddItem(itemData))
        {
            // Notificar al QuestManager
            QuestManager qm = FindFirstObjectByType<QuestManager>();
            if (qm != null && itemData.collectTag != "")
                qm.OnItemCollected(itemData.collectTag);

            // Ocultar el prompt
            if (interactPrompt != null) interactPrompt.SetActive(false);

            // Desactivar el item del mundo
            gameObject.SetActive(false);
        }
        else
        {
            // Inventario lleno — mostrar mensaje
            AlertMessageUI alert = FindFirstObjectByType<AlertMessageUI>();
            if (alert != null)
                alert.ShowMessage("¡Inventario lleno!");
            else
                Debug.Log("[PickupItem] Inventario lleno para " + itemData.itemName);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 1f, 0.5f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
