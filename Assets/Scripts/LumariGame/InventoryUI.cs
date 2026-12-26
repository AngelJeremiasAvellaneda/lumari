using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Inventario genérico de 3 casillas.
///
/// Cada casilla tiene 3 estados visuales:
///   - Desactivado: sin item       → slotEmptySprite    en Casilla
///   - Con item:    tiene algo      → slotWithItemSprite en Casilla
///   - Seleccionado: tecla presion → slotSelectedSprite en Casilla
///
/// Imagen_Item cambia entre el sprite por defecto y el ícono del item.
/// Tecla_Numero NO cambia — es solo decorativo.
/// </summary>
public class InventoryUI : MonoBehaviour
{
    [System.Serializable]
    public class SlotUI
    {
        [Header("Casilla (el fondo — Casilla_1, Casilla_2, Casilla_3)")]
        [Tooltip("El Image de la casilla — cambia de sprite según estado")]
        public Image slotBackground;

        [Tooltip("Sprite cuando la casilla está VACÍA (Inventario_Desactivado)")]
        public Sprite slotEmptySprite;

        [Tooltip("Sprite cuando la casilla TIENE UN ITEM (morado)")]
        public Sprite slotWithItemSprite;

        [Tooltip("Sprite cuando la casilla está SELECCIONADA")]
        public Sprite slotSelectedSprite;

        [Header("Imagen del item (Imagen_Item — hijo de la casilla)")]
        [Tooltip("El Image del ícono del item")]
        public Image itemImage;

        [Tooltip("Sprite por defecto de Imagen_Item cuando no hay item (tu círculo)")]
        public Sprite itemEmptySprite;

        [Header("Cantidad (Cantidad_Item)")]
        [Tooltip("Texto que muestra cuántos items hay")]
        public TextMeshProUGUI quantityText;

        public bool useHudStyle;
        public Image selectionMarker;

        // Tecla_Numero NO va aquí — es puramente decorativa, no la tocamos
    }

    [Header("Las 3 casillas")]
    public SlotUI[] slots = new SlotUI[3];

    [Header("Referencias")]
    public PlayerInventory playerInventory;

    int _lastSelected = -1;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        if (playerInventory == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null)
                playerInventory = go.GetComponentInParent<PlayerInventory>()
                               ?? go.GetComponentInChildren<PlayerInventory>();
        }

        if (playerInventory == null)
        {
            Debug.LogWarning("[InventoryUI] No se encontró PlayerInventory.");
            return;
        }

        playerInventory.onInventoryChanged.AddListener(RefreshUI);
        RefreshUI();
    }

    void Update()
    {
        if (playerInventory == null) return;
        if (playerInventory.SelectedSlot != _lastSelected)
        {
            _lastSelected = playerInventory.SelectedSlot;
            RefreshUI();
        }
    }

    // ── actualizar UI ─────────────────────────────────────────────────────────
    public void RefreshUI()
    {
        if (playerInventory == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            var slotUI   = slots[i];
            var slotData = playerInventory.GetSlot(i);
            bool selected = (i == playerInventory.SelectedSlot);
            bool hasItem  = slotData != null && slotData.item != null && slotData.quantity > 0;

            if (slotUI == null) continue;
            if (slotUI.selectionMarker != null) slotUI.selectionMarker.enabled = selected && hasItem;

            // ── Fondo de la casilla ────────────────────────────────────────
            if (slotUI.slotBackground != null)
            {
                if (slotUI.useHudStyle)
                    slotUI.slotBackground.color = selected ? new Color(1f, 0.84f, 1f) : Color.white;
                else if (selected && slotUI.slotSelectedSprite != null)
                    slotUI.slotBackground.sprite = slotUI.slotSelectedSprite;
                else if (hasItem && slotUI.slotWithItemSprite != null)
                    slotUI.slotBackground.sprite = slotUI.slotWithItemSprite;
                else if (!hasItem && slotUI.slotEmptySprite != null)
                    slotUI.slotBackground.sprite = slotUI.slotEmptySprite;
            }

            // ── Imagen del item ────────────────────────────────────────────
            if (slotUI.itemImage != null)
            {
                Sprite icon = hasItem ? slotData.item.icon : slotUI.itemEmptySprite;
                slotUI.itemImage.sprite = icon;
                slotUI.itemImage.enabled = icon != null;
                slotUI.itemImage.color = Color.white;
            }

            // ── Cantidad ───────────────────────────────────────────────────
            if (slotUI.quantityText != null)
            {
                if (hasItem)
                {
                    int max = slotData.item.maxStack;
                    // Mostrar cantidad — si llegó al máximo mostrar en rojo
                    slotUI.quantityText.text  = slotData.quantity.ToString();
                    slotUI.quantityText.color = slotData.quantity >= max
                        ? new Color(1f, 0.3f, 0.3f)  // rojo = lleno
                        : Color.white;
                }
                else
                {
                    slotUI.quantityText.text = "";
                }
            }
        }
    }
}
