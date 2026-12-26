using System.Collections.Generic;
using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(Canvas))]
public sealed class Scene1Guide : MonoBehaviour
{
    [SerializeField] Transform portal;
    [SerializeField, Min(0.5f)] float portalRange = 3.5f;
    [FormerlySerializedAs("forestScene")]
    [SerializeField] string destinationScene = "Scene1_Forest";
    [SerializeField] string transitionMessage = "Entrando al bosque…";
    [SerializeField] QuestManager questManager;
    [SerializeField] string portalObjective;
    [SerializeField] bool showCreatureMarkers = true;
    [SerializeField] SistemaDialogo dialogue;
    [SerializeField] Sprite panel;
    [SerializeField] Sprite ornament;
    [SerializeField] Sprite symbol;
    [SerializeField, Min(5f)] float guideRange = 32f;

    sealed class Marker
    {
        public NPCInteractivo Creature;
        public Renderer Body;
        public RectTransform Rect;
        public CanvasGroup Group;
        public Color Color;
    }

    readonly List<Marker> markers = new();
    ThirdPersonController player;
    RectTransform layer;
    GameObject portalPrompt;
    GameObject transferCard;
    Light guideLight;
    bool loading;
    bool interactionHeld;

    void Start()
    {
        player = FindFirstObjectByType<ThirdPersonController>();
        layer = LumariUi.Stretch(transform, "Guías de Scene1");
        Transform pause = transform.Find("Pausa LÚMARI");
        if (pause != null) layer.SetSiblingIndex(pause.GetSiblingIndex());

        var button = LumariUi.Button(layer, "", new Vector2(0.5f, 0.54f), new Vector2(0, -74),
            new Vector2(310, 54), EnterPortal, panel, "Entrar al portal");
        LumariUi.PanelImage(LumariUi.Rect(button.transform, "Tecla", LumariUi.Center,
            new Vector2(-109, 0), new Vector2(38, 35)), panel);
        LumariUi.Text(button.transform, "E", 22, LumariUi.Gold, new Vector2(-109, 0), new Vector2(36, 38));
        LumariUi.Text(button.transform, "Entrar al portal", 22, Color.white, new Vector2(21, 0), new Vector2(220, 48));
        portalPrompt = button.gameObject;
        portalPrompt.SetActive(false);

        RectTransform card = LumariUi.Stretch(transform, "Transición del portal");
        LumariUi.Image(card, null, new Color(0.045f, 0.035f, 0.11f, 0.98f)).raycastTarget = true;
        LumariUi.Text(card, transitionMessage, 29, LumariUi.Gold, Vector2.zero, new Vector2(450, 75));
        transferCard = card.gameObject;
        transferCard.SetActive(false);

        if (!showCreatureMarkers) return;
        foreach (NPCInteractivo creature in FindObjectsByType<NPCInteractivo>(FindObjectsSortMode.None))
        {
            if (creature.gameObject.scene == gameObject.scene && creature.dialogos is { Length: > 0 })
                CreateMarker(creature);
        }

        var lightObject = new GameObject("Luz de guía de criaturas");
        lightObject.transform.SetParent(transform, false);
        guideLight = lightObject.AddComponent<Light>();
        guideLight.type = LightType.Point;
        guideLight.range = 2.6f;
        guideLight.shadows = LightShadows.None;
        guideLight.enabled = false;
    }

    void CreateMarker(NPCInteractivo creature)
    {
        Color accent;
        switch (creature.nombreNPC?.Trim())
        {
            case "Nyla": accent = new Color(0.84f, 0.55f, 1f); break;
            case "Mossu": accent = new Color(1f, 0.75f, 0.42f); break;
            case "Nebura": accent = new Color(0.45f, 0.72f, 1f); break;
            case "Aya": accent = new Color(1f, 0.57f, 0.83f); break;
            default: return;
        }

        RectTransform rect = LumariUi.Rect(layer, creature.nombreNPC, LumariUi.Center, Vector2.zero, new Vector2(126, 80));
        var group = rect.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        LumariUi.Image(LumariUi.Rect(rect, "Cristales", LumariUi.Center, new Vector2(0, 18),
            new Vector2(100, 63)), ornament, accent).preserveAspect = true;
        var icon = LumariUi.Image(LumariUi.Rect(rect, "Símbolo", LumariUi.Center, new Vector2(0, 20),
            new Vector2(35, 35)), symbol, Color.white);
        icon.preserveAspect = true;
        var glow = icon.gameObject.AddComponent<UnityEngine.UI.Shadow>();
        glow.effectColor = accent;
        glow.effectDistance = new Vector2(1.5f, -1.5f);
        LumariUi.PanelImage(LumariUi.Rect(rect, "Marco", LumariUi.Center, new Vector2(0, -17),
            new Vector2(119, 32)), panel);
        LumariUi.Text(rect, creature.nombreNPC, 17, LumariUi.Gold, new Vector2(0, -17), new Vector2(105, 30));
        rect.gameObject.SetActive(false);

        var body = creature.animatorNPC != null
            ? creature.animatorNPC.GetComponentInChildren<SkinnedMeshRenderer>()
            : creature.GetComponentInChildren<SkinnedMeshRenderer>();
        markers.Add(new Marker { Creature = creature, Body = body, Rect = rect, Group = group, Color = accent });
    }

    bool InteractionAvailable => player != null && !loading && Time.timeScale > 0f &&
        (dialogue == null || !dialogue.EstaHablando);

    bool CanEnter()
    {
        if (!InteractionAvailable || portal == null || !portal.gameObject.activeInHierarchy)
            return false;

        Vector3 offset = player.transform.position + Vector3.up * 0.8f - portal.position;
        return Mathf.Abs(offset.y) <= 2.8f && offset.x * offset.x + offset.z * offset.z <= portalRange * portalRange;
    }

    void Update()
    {
        bool held = false;
#if ENABLE_INPUT_SYSTEM
        held = Keyboard.current?.eKey.isPressed == true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        held |= Input.GetKey(KeyCode.E);
#endif
        bool pressed = held && !interactionHeld;
        interactionHeld = held;
        bool canEnter = CanEnter();
        if (portalPrompt.activeSelf != canEnter) portalPrompt.SetActive(canEnter);
        if (pressed && canEnter) EnterPortal();
    }

    void EnterPortal()
    {
        if (!CanEnter()) return;
        if (!Application.CanStreamedLevelBeLoaded(destinationScene))
        {
            Debug.LogError($"La escena {destinationScene} no está disponible para el portal.", this);
            return;
        }

        loading = true;
        if (questManager != null && !string.IsNullOrEmpty(portalObjective))
            questManager.CompleteBooleanQuest(portalObjective);
        portalPrompt.SetActive(false);
        transferCard.transform.SetAsLastSibling();
        transferCard.SetActive(true);
        SceneManager.LoadSceneAsync(destinationScene, LoadSceneMode.Single);
    }

    void LateUpdate()
    {
        if (guideLight == null) return;
        Camera camera = Camera.main;
        Marker nearest = null;
        Vector3 nearestPosition = default;
        float nearestDistance = 10f;
        float time = Time.time;

        foreach (Marker marker in markers)
        {
            bool visible = false;
            if (InteractionAvailable && camera != null && marker.Creature != null && marker.Creature.isActiveAndEnabled)
            {
                Vector3 origin = marker.Creature.transform.position;
                float distance = Vector3.Distance(player.transform.position, origin);
                float height = marker.Body != null ? marker.Body.bounds.max.y + 0.4f : origin.y + 1.65f;
                float pulse = Mathf.Sin(time * 2.7f + origin.x);
                Vector3 head = new Vector3(origin.x, height + pulse * 0.1f, origin.z);

                if (distance < guideRange)
                {
                    Vector3 viewport = camera.WorldToViewportPoint(head);
                    if (viewport.z > 0f && viewport.x > 0.035f && viewport.x < 0.965f &&
                        viewport.y > 0.04f && viewport.y < 0.95f &&
                        RectTransformUtility.ScreenPointToLocalPointInRectangle(layer,
                            camera.WorldToScreenPoint(head), null, out Vector2 position))
                    {
                        marker.Rect.anchoredPosition = position;
                        marker.Group.alpha = (0.88f + pulse * 0.12f) *
                            Mathf.InverseLerp(guideRange, guideRange * 0.7f, distance);
                        visible = true;
                        if (distance < nearestDistance)
                        {
                            nearestDistance = distance;
                            nearest = marker;
                            nearestPosition = head;
                        }
                    }
                }
            }
            if (marker.Rect.gameObject.activeSelf != visible) marker.Rect.gameObject.SetActive(visible);
        }

        guideLight.enabled = nearest != null;
        if (nearest != null)
        {
            guideLight.transform.position = nearestPosition;
            guideLight.color = nearest.Color;
            guideLight.intensity = 0.8f + Mathf.Sin(time * 2.7f) * 0.2f;
        }
    }
}
