using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Central light/health manager for the player.
/// Light goes from 0 (dead) to 100 (full).
/// Other scripts call Drain() and Heal() on this component.
/// </summary>
public class PlayerLightHealth : MonoBehaviour
{
    [Header("Light Health")]
    [Tooltip("Starting light amount (0-100)")]
    [Range(0f, 100f)]
    public float currentLight = 100f;

    [Tooltip("Maximum light (always 100, exposed for UI reference)")]
    public float maxLight = 100f;

    [Tooltip("Light cannot drop below this value (0 = can die)")]
    [Range(0f, 50f)]
    public float minimumLight = 0f;

    [Header("Game Over")]
    [Tooltip("Nombre exacto de la escena del menú principal")]
    public string mainMenuScene = "MainMenu";

    [Tooltip("Segundos de espera antes de volver al menú (para mostrar mensaje)")]
    public float gameOverDelay = 2f;
    [Tooltip("Fired every frame the light value changes — passes current 0-1 normalized value")]
    public UnityEvent<float> onLightChanged;

    [Tooltip("Fired once when light reaches minimumLight")]
    public UnityEvent onLightDepleted;

    bool _depleted = false;

    // ── public API ────────────────────────────────────────────────────────────

    /// <summary>Current light as 0..1 normalized value.</summary>
    public float NormalizedLight => currentLight / maxLight;

    /// <summary>Drain light by amount per second. Called each frame by MimicDrain.</summary>
    public void Drain(float amountPerSecond)
    {
        if (_depleted) return;
        float prev = currentLight;
        currentLight = Mathf.Max(minimumLight, currentLight - amountPerSecond * Time.deltaTime);
        if (!Mathf.Approximately(currentLight, prev))
            NotifyChanged();
        if (currentLight <= minimumLight && !_depleted)
        {
            _depleted = true;
            onLightDepleted?.Invoke();
            StartCoroutine(GoToMainMenu());
        }
    }

    /// <summary>Heal light by amount per second. Called each frame by MushroomHeal.</summary>
    public void Heal(float amountPerSecond)
    {
        if (currentLight >= maxLight) return;
        float prev = currentLight;
        currentLight = Mathf.Min(maxLight, currentLight + amountPerSecond * Time.deltaTime);
        if (!Mathf.Approximately(currentLight, prev))
        {
            _depleted = false;
            NotifyChanged();
        }
    }

    // ── internals ─────────────────────────────────────────────────────────────
    void NotifyChanged()
    {
        onLightChanged?.Invoke(NormalizedLight);
    }

    // Expose for editor preview
    void OnValidate()
    {
        currentLight = Mathf.Clamp(currentLight, 0f, maxLight);
    }

    IEnumerator GoToMainMenu()
    {
        // Mostrar mensaje de alerta si hay uno
        AlertMessageUI alert = FindFirstObjectByType<AlertMessageUI>();
        if (alert != null)
            alert.ShowMessage("La oscuridad te consumió...");

        yield return new WaitForSeconds(gameOverDelay);

        SceneManager.LoadScene(mainMenuScene);
    }
}
