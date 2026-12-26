using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DefaultExecutionOrder(-100)]
public class PausaLumari : MonoBehaviour
{
    [SerializeField] Canvas forestCanvas;
    [SerializeField] GameObject[] previousPanels;
    [SerializeField] LightHealthUI lightHud;
    [SerializeField] InventoryUI inventoryHud;
    [SerializeField] QuestPanelUI questHud;
    [SerializeField] PlayerInventory inventory;
    [SerializeField] Sprite panelArt, portraitArt, meterArt, slotArt, pauseArt, buttonArt,
        ornamentArt, interactionIcon, questIcon;
    [SerializeField, Min(0.5f)] float notificationDuration = 2.8f;

    const string VolumeKey = "Lumari.MasterVolume";
    [SerializeField] ForestHud hud;
    [SerializeField] CanvasGroup overlay;
    [SerializeField] RectTransform card;
    [SerializeField] GameObject actions, settings;
    [SerializeField] Button continueButton, settingsButton, restartButton, mainMenuButton, settingsBackButton;
    [SerializeField] Slider volume;
    [SerializeField] TextMeshProUGUI volumeReadout;
    Vector3 cardScale;
    bool paused, closing, changingScene, ownsPause;
    float previousTimeScale;
    CursorLockMode previousLock;
    bool previousVisibility;
    GameObject previousSelection;

    void Awake()
    {
        if (forestCanvas == null) return;
        if (previousPanels != null)
            foreach (GameObject panel in previousPanels)
                if (panel != null) LumariUi.HideLegacy(panel);

        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, AudioListener.volume);
        if (hud == null && overlay == null) BuildEditableLayout();
        if (hud != null)
        {
            if (lightHud == null) lightHud = hud.GetComponent<LightHealthUI>();
            if (inventoryHud == null) inventoryHud = hud.GetComponent<InventoryUI>();
            hud.Connect(lightHud, inventoryHud, questHud, inventory, TogglePause);
        }
        if (overlay != null) ConnectPause();
    }

    // Used by the editor to save the layout as normal scene objects.
    public void BuildEditableLayout()
    {
        if (forestCanvas == null || hud != null || overlay != null) return;
        if (previousPanels != null)
            foreach (GameObject panel in previousPanels)
                if (panel != null) LumariUi.HideLegacy(panel);

        hud = LumariUi.Stretch(forestCanvas.transform, "HUD LÚMARI").gameObject.AddComponent<ForestHud>();
        hud.BuildLayout(inventory != null ? inventory.slotCount : 0, panelArt, portraitArt, meterArt,
            slotArt, pauseArt, interactionIcon, questIcon, notificationDuration);
        BuildPause();
    }

    void Update()
    {
        if (overlay == null || changingScene) return;
        bool escape = false;
#if ENABLE_INPUT_SYSTEM
        escape = Keyboard.current?.escapeKey.wasPressedThisFrame == true
            || Gamepad.current?.startButton.wasPressedThisFrame == true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        escape |= Input.GetKeyDown(KeyCode.Escape);
#endif
        if (escape)
        {
            if (paused && settings.activeSelf) ShowSettings(false);
            else TogglePause();
        }

        if (!overlay.gameObject.activeSelf) return;
        overlay.alpha = Mathf.MoveTowards(overlay.alpha, paused ? 1f : 0f, Time.unscaledDeltaTime * 6f);
        card.localScale = cardScale * Mathf.Lerp(0.96f, 1f, Mathf.SmoothStep(0, 1, overlay.alpha));
        if (closing && overlay.alpha <= 0f)
        {
            overlay.gameObject.SetActive(false);
            closing = false;
            ReleasePause();
        }
    }

    public void TogglePause()
    {
        if (overlay == null || changingScene || closing) return;
        if (paused)
        {
            paused = false;
            closing = true;
            overlay.interactable = false;
            return;
        }

        previousTimeScale = Time.timeScale;
        previousLock = Cursor.lockState;
        previousVisibility = Cursor.visible;
        previousSelection = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        ownsPause = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        paused = true;
        overlay.gameObject.SetActive(true);
        overlay.interactable = true;
        ShowSettings(false);
    }

    void ReleasePause()
    {
        if (!ownsPause) return;
        ownsPause = false;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousLock;
        Cursor.visible = previousVisibility;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(previousSelection);
    }

    void OnDisable()
    {
        ReleasePause();
        paused = closing = false;
        if (overlay != null) overlay.gameObject.SetActive(false);
    }

    public void VolverAlMenu() => ChangeScene("MainMenu");

    void ChangeScene(string scene)
    {
        if (changingScene || !Application.CanStreamedLevelBeLoaded(scene)) return;
        changingScene = true;
        ReleasePause();
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(scene);
    }

    void BuildPause()
    {
        var root = LumariUi.Stretch(forestCanvas.transform, "Pausa LÚMARI");
        overlay = root.gameObject.AddComponent<CanvasGroup>();
        var blocker = LumariUi.Image(root, null, new Color(0.03f, 0.025f, 0.105f, 0.22f));
        blocker.raycastTarget = true;

        card = LumariUi.Rect(root, "Panel de pausa", LumariUi.Center,
            Vector2.zero, new Vector2(560, 492));
        LumariUi.PanelImage(card, panelArt);
        if (ornamentArt != null)
        {
            foreach (float x in new[] {-240f, 240f})
            {
                var corner = LumariUi.Rect(card, "Cristales", LumariUi.Center,
                    new Vector2(x, -205), new Vector2(126, 78));
                LumariUi.Image(corner, ornamentArt, Color.white).preserveAspect = true;
                if (x > 0) corner.localScale = new Vector3(-1, 1, 1);
            }
        }
        var title = LumariUi.Text(card, "PAUSA", 47, LumariUi.Gold, new Vector2(0, 154), new Vector2(410, 62));
        title.characterSpacing = 3;

        actions = LumariUi.Stretch(card, "Acciones de pausa").gameObject;
        continueButton = PauseButton(actions.transform, "Continuar", 64);
        restartButton = PauseButton(actions.transform, "Reiniciar", -6);
        settingsButton = PauseButton(actions.transform, "Configuración", -76);
        mainMenuButton = PauseButton(actions.transform, "Volver al menú principal", -146);

        settings = LumariUi.Stretch(card, "Configuración").gameObject;
        volumeReadout = LumariUi.Text(settings.transform, "Volumen general", 23, Color.white,
            new Vector2(0, 62), new Vector2(410, 42));
        var sliderRect = LumariUi.Rect(settings.transform, "Volumen", LumariUi.Center,
            new Vector2(0, 4), new Vector2(350, 34));
        volume = LumariUi.Slider(sliderRect, true);
        settingsBackButton = PauseButton(settings.transform, "Volver a pausa", -146);
        settings.SetActive(false);
        root.gameObject.SetActive(false);
    }

    void ConnectPause()
    {
        cardScale = card.localScale;
        overlay.alpha = 0f;
        overlay.gameObject.SetActive(false);
        continueButton.onClick.AddListener(TogglePause);
        restartButton.onClick.AddListener(() => ChangeScene(gameObject.scene.name));
        settingsButton.onClick.AddListener(() => ShowSettings(true));
        mainMenuButton.onClick.AddListener(VolverAlMenu);
        settingsBackButton.onClick.AddListener(() => ShowSettings(false));
        volume.SetValueWithoutNotify(AudioListener.volume);
        volumeReadout.text = $"Volumen general · {volume.value:P0}";
        volume.onValueChanged.AddListener(value =>
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat(VolumeKey, value);
            volumeReadout.text = $"Volumen general · {value:P0}";
        });
    }

    Button PauseButton(Transform parent, string label, float y)
    {
        return LumariUi.Button(parent, label, LumariUi.Center, new Vector2(0, y),
            new Vector2(405, 61), null, buttonArt);
    }

    void ShowSettings(bool show)
    {
        bool wasInSettings = settings.activeSelf;
        if (wasInSettings && !show) PlayerPrefs.Save();
        actions.SetActive(!show);
        settings.SetActive(show);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(show ? volume.gameObject :
                (wasInSettings ? settingsButton : continueButton).gameObject);
    }
}
