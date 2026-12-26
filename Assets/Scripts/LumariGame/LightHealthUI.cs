using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Barra de vida de luz del player.
/// SETUP: Añadí este script a un Slider existente en tu Canvas.
/// El Slider maneja posicion/tamaño/diseño — este script solo
/// actualiza el valor y el color del fill.
/// </summary>
public class LightHealthUI : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("El Slider de Unity que actúa como barra de vida. Asigná el mismo GameObject o uno hijo.")]
    public Slider lightSlider;

    [Tooltip("Texto opcional que muestra el porcentaje (TextMeshPro)")]
    public TextMeshProUGUI lightText;

    [Tooltip("PlayerLightHealth a leer. Vacío = auto-buscar por tag 'Player'.")]
    public PlayerLightHealth playerHealth;

    [Header("Colores del fill")]
    public Color colorFull   = new Color(0.3f, 1f,  0.9f); // cyan
    public Color colorMedium = new Color(1f,   0.9f, 0.2f); // amarillo
    public Color colorLow    = new Color(1f,   0.15f, 0.1f); // rojo

    [Header("Animación")]
    [Tooltip("Velocidad con la que el slider sigue el valor real")]
    public float lerpSpeed = 8f;

    // ── privados ──────────────────────────────────────────────────────────────
    Image _fillImage;
    float _displayedValue = 1f;

    void Start()
    {
        if (playerHealth == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null)
                playerHealth = go.GetComponentInChildren<PlayerLightHealth>()
                            ?? go.GetComponentInParent<PlayerLightHealth>();
        }

        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerLightHealth>();
        if (playerHealth == null)
        {
            Debug.LogWarning("[LightHealthUI] No se encontró PlayerLightHealth.");
            return;
        }

        // Si no hay slider asignado, buscarlo en este mismo GameObject
        if (lightSlider == null)
            lightSlider = GetComponent<Slider>();

        if (lightSlider == null)
        {
            Debug.LogWarning("[LightHealthUI] No hay Slider asignado ni en este GameObject.");
            return;
        }

        lightSlider.minValue     = 0f;
        lightSlider.maxValue     = 1f;
        lightSlider.interactable = false;

        // Buscar la imagen del fill para cambiarle color
        Transform fillTr = lightSlider.fillRect;
        if (fillTr != null)
            _fillImage = fillTr.GetComponent<Image>();

        _displayedValue = playerHealth.NormalizedLight;
        lightSlider.value = _displayedValue;
    }

    void Update()
    {
        if (playerHealth == null || lightSlider == null) return;

        float target = playerHealth.NormalizedLight;
        _displayedValue = Mathf.Lerp(_displayedValue, target, lerpSpeed * Time.deltaTime);

        lightSlider.value = _displayedValue;

        if (_fillImage != null)
            _fillImage.color = GetColor(_displayedValue);

        if (lightText != null)
            lightText.text = Mathf.RoundToInt(playerHealth.currentLight) + "%";
    }

    Color GetColor(float fill)
    {
        if (fill >= 0.75f)
            return Color.Lerp(colorMedium, colorFull,   (fill - 0.75f) / 0.25f);
        if (fill >= 0.25f)
            return Color.Lerp(colorLow,    colorMedium, (fill - 0.25f) / 0.50f);
        return colorLow;
    }
}
