using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Inventario del player. 3 casillas, teclas 1/2/3 para seleccionar,
/// F para consumir, G para tirar.
/// Añadí este script al PlayerArmature.
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Número de casillas del inventario")]
    public int slotCount = 3;

    [Header("Mano del player")]
    [Tooltip("Transform donde aparece el objeto en la mano (hijo del PlayerArmature, ej: 'HandAttach')")]
    public Transform handAttachPoint;

    [Tooltip("Fuerza con la que se tira el item al suelo")]
    public float throwForce = 5f;

    [Header("Eventos")]
    public UnityEvent onInventoryChanged;

    // ── datos del inventario ──────────────────────────────────────────────────
    [System.Serializable]
    public class InventorySlot
    {
        public ItemData item     = null;
        public int      quantity = 0;
    }

    public List<InventorySlot> slots = new List<InventorySlot>();

    // ── estado ────────────────────────────────────────────────────────────────
    int  _selectedSlot   = 0;
    GameObject _handObject = null;   // objeto instanciado en la mano

    PlayerLightHealth _health;

    // ── API pública ───────────────────────────────────────────────────────────
    public int SelectedSlot => _selectedSlot;
    public InventorySlot GetSlot(int i) => i >= 0 && i < slots.Count ? slots[i] : null;

    /// <summary>Intenta añadir un item. Devuelve true si se pudo.</summary>
    public bool AddItem(ItemData item)
    {
        // Buscar casilla que ya tenga ese item y no esté llena
        foreach (var slot in slots)
        {
            if (slot.item == item && slot.quantity < item.maxStack)
            {
                slot.quantity++;
                NotifyChanged();
                return true;
            }
        }

        // Buscar casilla vacía
        foreach (var slot in slots)
        {
            if (slot.item == null)
            {
                slot.item     = item;
                slot.quantity = 1;
                NotifyChanged();
                return true;
            }
        }

        return false; // inventario lleno
    }

    /// <summary>Quitar un item de una casilla.</summary>
    public void RemoveItem(int slotIndex, int amount = 1)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count) return;
        var slot = slots[slotIndex];
        if (slot.item == null) return;

        slot.quantity -= amount;
        if (slot.quantity <= 0)
        {
            slot.item     = null;
            slot.quantity = 0;
        }

        NotifyChanged();
    }

    // ─────────────────────────────────────────────────────────────────────────
    void Awake()
    {
        // Inicializar casillas
        slots.Clear();
        for (int i = 0; i < slotCount; i++)
            slots.Add(new InventorySlot());
    }

    void Start()
    {
        _health = GetComponent<PlayerLightHealth>()
               ?? GetComponentInChildren<PlayerLightHealth>();
    }

    void Update()
    {
        HandleSlotSelection();
        HandleConsume();
        HandleThrow();
    }

    // ── selección de casilla ──────────────────────────────────────────────────
    void HandleSlotSelection()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null) return;

        if (kb.digit1Key.wasPressedThisFrame) SelectSlot(0);
        else if (kb.digit2Key.wasPressedThisFrame) SelectSlot(1);
        else if (kb.digit3Key.wasPressedThisFrame) SelectSlot(2);
#else
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectSlot(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) SelectSlot(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) SelectSlot(2);
#endif
    }

    void SelectSlot(int index)
    {
        if (index >= slots.Count) return;
        _selectedSlot = index;
        UpdateHandObject();
        NotifyChanged();
    }

    // ── consumir (F) ──────────────────────────────────────────────────────────
    void HandleConsume()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null || !kb.fKey.wasPressedThisFrame) return;
#else
        if (!Input.GetKeyDown(KeyCode.F)) return;
#endif
        var slot = slots[_selectedSlot];
        if (slot.item == null || !slot.item.isConsumable) return;

        // Curar al player
        if (_health != null)
            _health.Heal(slot.item.healAmount / Time.deltaTime * 0.016f); // aplica de golpe

        // Versión directa: añadir directo a currentLight
        if (_health != null)
        {
            _health.currentLight = Mathf.Min(
                _health.maxLight,
                _health.currentLight + slot.item.healAmount);
        }

        RemoveItem(_selectedSlot);
        UpdateHandObject();
    }

    // ── tirar (G) ─────────────────────────────────────────────────────────────
    void HandleThrow()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null || !kb.gKey.wasPressedThisFrame) return;
#else
        if (!Input.GetKeyDown(KeyCode.G)) return;
#endif
        var slot = slots[_selectedSlot];
        if (slot.item == null) return;

        // Instanciar el prefab en el mundo frente al player
        if (slot.item.worldPrefab != null)
        {
            Vector3 spawnPos = transform.position +
                               transform.forward * 1.2f +
                               Vector3.up * 1f;
            GameObject dropped = Instantiate(slot.item.worldPrefab, spawnPos,
                                             Quaternion.identity);
            dropped.SetActive(true);

            // Darle impulso hacia adelante
            Rigidbody rb = dropped.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddForce(transform.forward * throwForce + Vector3.up * 2f,
                            ForceMode.Impulse);
        }

        RemoveItem(_selectedSlot);
        UpdateHandObject();
    }

    // ── objeto en la mano ─────────────────────────────────────────────────────
    void UpdateHandObject()
    {
        // Destruir objeto anterior en la mano
        if (_handObject != null)
        {
            Destroy(_handObject);
            _handObject = null;
        }

        if (handAttachPoint == null) return;

        var slot = slots[_selectedSlot];
        if (slot.item == null || !slot.item.isHoldable) return;
        if (slot.item.handPrefab == null) return;

        _handObject = Instantiate(slot.item.handPrefab, handAttachPoint);
        _handObject.transform.localPosition = Vector3.zero;
        _handObject.transform.localRotation = Quaternion.identity;
        _handObject.transform.localScale    = Vector3.one;
    }

    void NotifyChanged()
    {
        onInventoryChanged?.Invoke();
    }
}
