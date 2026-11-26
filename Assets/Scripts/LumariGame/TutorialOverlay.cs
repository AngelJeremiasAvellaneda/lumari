using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Panel de tutorial de controles al inicio de la escena.
///
/// SETUP:
///   1. Creá un Panel en tu Canvas que cubra la pantalla (o parte).
///   2. Dentro, poné imágenes para cada tecla (W, A, S, D, Space, Shift).
///   3. Cada imagen tiene dos estados: pendiente / completado (asignás vos).
///   4. Añadí este script al Panel y asigná las referencias.
///
/// FUNCIONAMIENTO:
///   - El panel aparece al inicio y se queda visible X segundos.
///   - Cuando el jugador usa una tecla, su imagen cambia al estado "completado".
///   - Cuando TODAS las teclas están usadas, el panel hace fade out con transición suave.
///   - También desaparece si pasa el tiempo máximo.
/// </summary>
public class TutorialOverlay : MonoBehaviour
{
    [Header("Panel")]
    [Tooltip("El panel contenedor del tutorial (este mismo GameObject o uno hijo)")]
    public GameObject tutorialPanel;

    [Tooltip("Tiempo máximo que el panel permanece visible aunque no se completen todas las teclas")]
    public float maxDisplayTime = 15f;

    [Tooltip("Tiempo de fade out al completar o al expirar")]
    public float fadeOutDuration = 1.2f;

    [Header("Teclas — imágenes")]
    [Tooltip("Imagen de la tecla W")]
    public Image keyW;
    [Tooltip("Imagen de la tecla A")]
    public Image keyA;
    [Tooltip("Imagen de la tecla S")]
    public Image keyS;
    [Tooltip("Imagen de la tecla D")]
    public Image keyD;
    [Tooltip("Imagen de SPACE (saltar)")]
    public Image keySpace;
    [Tooltip("Imagen de SHIFT (correr)")]
    public Image keyShift;

    [Header("Sprites de estado")]
    [Tooltip("Sprite cuando la tecla NO ha sido presionada aún")]
    public Sprite spritePending;
    [Tooltip("Sprite cuando la tecla YA fue presionada (completado)")]
    public Sprite spriteCompleted;

    [Header("Color de completado (alternativo a sprite)")]
    [Tooltip("Si no usás sprites distintos, el color cambia al completar")]
    public Color colorPending   = Color.white;
    public Color colorCompleted = new Color(0.3f, 1f, 0.5f);

    [Header("Audio")]
    public AudioClip keyPressSound;
    [Range(0,1)] public float keyPressSoundVolume = 0.5f;
    public AudioClip tutorialCompleteSound;
    [Range(0,1)] public float completeSoundVolume = 0.7f;

    // ── estado ────────────────────────────────────────────────────────────────
    bool _w, _a, _s, _d, _space, _shift;
    bool _completed = false;
    float _timer = 0f;
    CanvasGroup _canvasGroup;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        if (tutorialPanel == null) tutorialPanel = gameObject;

        _canvasGroup = tutorialPanel.GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
            _canvasGroup = tutorialPanel.AddComponent<CanvasGroup>();
        _canvasGroup.alpha = 1f;
        tutorialPanel.SetActive(true);

        // Estado inicial de todas las teclas
        SetKeyState(keyW,     false);
        SetKeyState(keyA,     false);
        SetKeyState(keyS,     false);
        SetKeyState(keyD,     false);
        SetKeyState(keySpace, false);
        SetKeyState(keyShift, false);
    }

    void Update()
    {
        if (_completed) return;

        _timer += Time.deltaTime;

        // Detectar teclas con el nuevo Input System
        DetectKeys();

        // Verificar si todas completadas
        if (_w && _a && _s && _d && _space && _shift)
        {
            _completed = true;
            if (tutorialCompleteSound != null)
                AudioSource.PlayClipAtPoint(tutorialCompleteSound,
                    Camera.main.transform.position, completeSoundVolume);
            StartCoroutine(FadeOut());
            return;
        }

        // Tiempo máximo expirado
        if (_timer >= maxDisplayTime)
        {
            _completed = true;
            StartCoroutine(FadeOut());
        }
    }

    // ── detección de teclas ───────────────────────────────────────────────────
    void DetectKeys()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (!_w     && (kb.wKey.wasPressedThisFrame     || kb.upArrowKey.wasPressedThisFrame))
            MarkKey(ref _w, keyW);

        if (!_a     && (kb.aKey.wasPressedThisFrame     || kb.leftArrowKey.wasPressedThisFrame))
            MarkKey(ref _a, keyA);

        if (!_s     && (kb.sKey.wasPressedThisFrame     || kb.downArrowKey.wasPressedThisFrame))
            MarkKey(ref _s, keyS);

        if (!_d     && (kb.dKey.wasPressedThisFrame     || kb.rightArrowKey.wasPressedThisFrame))
            MarkKey(ref _d, keyD);

        if (!_space && kb.spaceKey.wasPressedThisFrame)
            MarkKey(ref _space, keySpace);

        if (!_shift && (kb.leftShiftKey.wasPressedThisFrame || kb.rightShiftKey.wasPressedThisFrame))
            MarkKey(ref _shift, keyShift);
    }

    void MarkKey(ref bool flag, Image keyImage)
    {
        flag = true;
        SetKeyState(keyImage, true);

        if (keyPressSound != null)
            AudioSource.PlayClipAtPoint(keyPressSound,
                Camera.main.transform.position, keyPressSoundVolume);
    }

    void SetKeyState(Image img, bool completed)
    {
        if (img == null) return;

        if (spriteCompleted != null && spritePending != null)
            img.sprite = completed ? spriteCompleted : spritePending;

        img.color = completed ? colorCompleted : colorPending;
    }

    // ── fade out ──────────────────────────────────────────────────────────────
    IEnumerator FadeOut()
    {
        float t = 0f;
        float startAlpha = _canvasGroup.alpha;

        while (t < fadeOutDuration)
        {
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t / fadeOutDuration);
            t += Time.deltaTime;
            yield return null;
        }

        _canvasGroup.alpha = 0f;
        tutorialPanel.SetActive(false);
    }
}
