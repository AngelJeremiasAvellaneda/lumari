using UnityEngine;

/// <summary>
/// Define un tipo de item del juego.
/// Creá uno por cada tipo: Hongo, Cristal, Linterna.
/// GameObject → Create → LumariGame → ItemData
/// </summary>
[CreateAssetMenu(fileName = "NewItem", menuName = "LumariGame/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("Identificación")]
    public string itemName = "Item";
    public Sprite icon;                  // ícono para el inventario UI
    public GameObject worldPrefab;       // prefab que aparece en el mundo al tirar
    public GameObject handPrefab;        // prefab que aparece en la mano del player

    [Header("Tipo")]
    public bool isConsumable = false;    // si F lo consume
    public bool isHoldable   = true;     // si aparece en la mano al seleccionar

    [Header("Consumible (solo si isConsumable = true)")]
    public float healAmount  = 30f;      // vida que restaura al consumirlo

    [Header("Recolección")]
    public int   maxStack    = 4;        // máximo que puede tener en inventario
    public string collectTag = "";       // tag del pickup en el mundo (ej: "MushroomRed")
}
