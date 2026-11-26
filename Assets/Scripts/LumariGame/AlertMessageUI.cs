using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Sistema de mensajes de alerta al centro de la pantalla.
///
/// SETUP:
///   1. Añadí este script a un GameObject en tu Canvas.
///   2. Asigná un Panel con un TextMeshProUGUI hijo.
///   3. Llamá ShowMessage() desde otros scripts.
///
/// MENSAJES AUTOMÁTICOS:
///   - Cuando Mimic drena (playerHealth bajo threshold): mensaje de peligro
///   - Cuando vida baja al mínimo: mensaje de buscar luz
/// </summary>
public class AlertMessageUI : MonoBehaviour
{
    [Header("Referencias UI")]
    [Tooltip("Panel contenedor del mensaje (con Image de fondo)")]
    public GameObject messagePanel;

    [Tooltip("Texto del mensaje")]
    public TextMeshProUGUI messageText;

    [Header("Mensajes configurables")]
    [Tooltip("Mensaje cuando el Mimic te está consumiendo")]
    [TextArea] public string mimicDrainMessage = "¡CORRE! No dejes que la oscuridad te atrape...";

    [Tooltip("Mensaje cuando la luz está muy baja")]
    [TextArea] public string lowLightMessage = "Tu luz se desvanece... acércate a una fuente de luz intensa.";

    [Header("Umbrales")]
    [Tooltip("% de vida por debajo del cual mostrar el mensaje de luz baja (0-1)")]
    [Range(0f, 1f)] public float lowLightThreshold = 0.3f;

    [Header("Animación")]
    [Tooltip("Tiempo que el mensaje permanece visible")]
    public float displayDuration = 3f;

    [Tooltip("Tiempo de fade in/out")]
    public float fadeDuration = 0.4f;

    [Tooltip("Segundos mínimos entre mensajes del mismo tipo")]
    public float messageCooldown = 5f;

    [Header("Audio")]
    public AudioClip alertSound;
    [Range(0, 1)] public float alertVolume = 0.7f;

    // ── privados ──────────────────────────────────────────────────────────────
    PlayerLightHealth _playerHealth;
    CanvasGroup       _canvasGroup;
    Coroutine         _showRoutine;

    float _lastMimicMessageTime  = -99f;
    float _lastLowLightMessageTime = -99f;

    // ── mensajes customizados externos ────────────────────────────────────────
    // Otros scripts pueden registrar mensajes con tags para futuras mecánicas
    System.Collections.Generic.Dictionary<string, string> _taggedMessages
        = new System.Collections.Generic.Dictionary<string, string>();

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        GameObject go = GameObject.FindGameObjectWithTag("Player");
        if (go != null)
            _playerHealth = go.GetComponentInChildren<PlayerLightHealth>()
                         ?? go.GetComponentInParent<PlayerLightHealth>();

        // Asegurar CanvasGroup para fade
        _canvasGroup = messagePanel != null
            ? messagePanel.GetComponent<CanvasGroup>()
            : null;
        if (_canvasGroup == null && messagePanel != null)
            _canvasGroup = messagePanel.AddComponent<CanvasGroup>();

        if (messagePanel != null) messagePanel.SetActive(false);
    }

    void Update()
    {
        if (_playerHealth == null) return;

        float normalizedLight = _playerHealth.NormalizedLight;

        // Detectar drenaje por Mimic (vida bajando rápido)
        // MimicDrain llama directamente ShowMimicDrainAlert()

        // Detectar vida baja
        if (normalizedLight <= lowLightThreshold &&
            Time.time - _lastLowLightMessageTime > messageCooldown)
        {
            _lastLowLightMessageTime = Time.time;
            ShowMessage(lowLightMessage);
        }
    }

    // ── API pública ───────────────────────────────────────────────────────────

    /// <summary>Mostrar un mensaje de texto libre.</summary>
    public void ShowMessage(string text)
    {
        if (_showRoutine != null) StopCoroutine(_showRoutine);
        _showRoutine = StartCoroutine(ShowRoutine(text));
    }

    /// <summary>Llamado por MimicDrain cuando empieza a drenar.</summary>
    public void ShowMimicDrainAlert()
    {
        if (Time.time - _lastMimicMessageTime < messageCooldown) return;
        _lastMimicMessageTime = Time.time;
        ShowMessage(mimicDrainMessage);
    }

    /// <summary>
    /// Registrar un mensaje para un tag específico (para mecánicas futuras).
    /// Llamar con ShowTaggedMessage(tag) cuando ocurra el evento.
    /// </summary>
    public void RegisterTaggedMessage(string tag, string message)
    {
        _taggedMessages[tag] = message;
    }

    /// <summary>Mostrar mensaje asociado a un tag.</summary>
    public void ShowTaggedMessage(string tag)
    {
        if (_taggedMessages.TryGetValue(tag, out string msg))
            ShowMessage(msg);
    }

    // ── coroutine ─────────────────────────────────────────────────────────────
    IEnumerator ShowRoutine(string text)
    {
        if (messagePanel == null || _canvasGroup == null) yield break;

        if (messageText != null) messageText.text = text;
        messagePanel.SetActive(true);

        if (alertSound != null)
            AudioSource.PlayClipAtPoint(alertSound, Camera.main.transform.position, alertVolume);

        // Fade in
        float t = 0f;
        while (t < fadeDuration)
        {
            _canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            t += Time.deltaTime;
            yield return null;
        }
        _canvasGroup.alpha = 1f;

        // Esperar
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        t = 0f;
        while (t < fadeDuration)
        {
            _canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            t += Time.deltaTime;
            yield return null;
        }
        _canvasGroup.alpha = 0f;
        messagePanel.SetActive(false);
    }
}
