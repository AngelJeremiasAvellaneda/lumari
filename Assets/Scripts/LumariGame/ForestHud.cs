using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ForestHud : MonoBehaviour
{
    sealed class Notice
    {
        public string title, body;
        public Sprite icon;
        public QuestManager.Quest quest;
    }

    static ForestHud active;
    readonly List<Notice> pending = new();
    [SerializeField] CanvasGroup toast;
    [SerializeField] TextMeshProUGUI toastTitle, toastBody, promptLabel, percentage, summary;
    [SerializeField] Image toastIcon;
    [SerializeField] GameObject prompt;
    [SerializeField] Slider lightSlider;
    [SerializeField] Button pauseButton;
    [SerializeField] Button[] slotButtons;
    [SerializeField] InventoryUI.SlotUI[] slotViews;
    [SerializeField] Sprite defaultIcon;
    [SerializeField] float duration;
    Notice current;
    Coroutine showing;
    Vector3 toastScale;
    readonly List<PickupItem> nearby = new();
    readonly List<NPCInteractivo> dialogueNearby = new();

    public void BuildLayout(int slotCount, Sprite panel, Sprite portrait, Sprite meterArt,
        Sprite slotArt, Sprite pauseArt, Sprite interact, Sprite mission, float noticeDuration)
    {
        duration = noticeDuration;
        defaultIcon = mission != null ? mission : interact;
        var root = (RectTransform)transform;
        var topLeft = new Vector2(0, 1);
        var topRight = Vector2.one;
        var bottom = new Vector2(0.5f, 0);

        if (portrait != null)
            LumariUi.Image(LumariUi.Rect(root, "Retrato", topLeft, new Vector2(105, -101),
                new Vector2(180, 176)), portrait, Color.white).preserveAspect = true;

        var meter = LumariUi.Rect(root, "Luz vital", topLeft, new Vector2(352, -87), new Vector2(334, 46));
        var track = LumariUi.Rect(meter, "Medidor", LumariUi.Center, Vector2.zero, new Vector2(278, 18));
        lightSlider = LumariUi.Slider(track, false);
        if (meterArt != null)
        {
            var frame = LumariUi.Image(LumariUi.Stretch(meter, "Marco de luz"), meterArt, Color.white);
            // The opaque center of the atlas frame sits behind the live fill.
            frame.transform.SetAsFirstSibling();
        }
        percentage = LumariUi.Text(meter, "100%", 18, LumariUi.Gold, new Vector2(0, -35), new Vector2(165, 28));

        var questCard = LumariUi.Rect(root, "Objetivos", topRight, new Vector2(-213, -178), new Vector2(365, 120));
        LumariUi.PanelImage(questCard, panel);
        if (defaultIcon != null)
            LumariUi.Image(LumariUi.Rect(questCard, "Icono de objetivos", LumariUi.Center,
                new Vector2(-143, 29), new Vector2(24, 24)), defaultIcon, Color.white).preserveAspect = true;
        LumariUi.Text(questCard, "OBJETIVOS", 16, LumariUi.Gold, new Vector2(14, 30), new Vector2(270, 24),
            TextAlignmentOptions.MidlineLeft);
        summary = LumariUi.Text(questCard, "Progreso de misiones", 19, Color.white, new Vector2(0, -14), new Vector2(302, 60),
            TextAlignmentOptions.MidlineLeft);
        summary.enableAutoSizing = true;
        summary.fontSizeMin = 14;
        summary.fontSizeMax = 19;

        pauseButton = LumariUi.Button(root, pauseArt != null ? "" : "Esc", topRight, new Vector2(-63, -62),
            new Vector2(78, 78), null, pauseArt, "Pausa  ·  Esc");
        var tray = LumariUi.Rect(root, "Inventario", bottom, new Vector2(0, 94), new Vector2(370, 112));
        int count = Mathf.Max(0, slotCount);
        slotButtons = new Button[count];
        slotViews = new InventoryUI.SlotUI[count];
        for (int i = 0; i < count; i++)
        {
            float stride = Mathf.Min(104, 360f / count);
            var button = LumariUi.Button(tray, "", LumariUi.Center,
                new Vector2((i - (count - 1) * 0.5f) * stride, 0), new Vector2(stride - 12, 86),
                null, slotArt, $"Casilla {i + 1}");
            var item = LumariUi.Image(LumariUi.Rect(button.transform, "Objeto", LumariUi.Center,
                Vector2.zero, new Vector2(57, 57)), null, Color.clear);
            item.preserveAspect = true;
            var quantity = LumariUi.Text(button.transform, "", 18, Color.white, new Vector2(0, -49),
                new Vector2(46, 26));
            LumariUi.Text(button.transform, (i + 1).ToString(), 18, LumariUi.Gold, new Vector2(0, 49),
                new Vector2(32, 26));
            var marker = LumariUi.Image(LumariUi.Rect(button.transform, "Selección", LumariUi.Center,
                new Vector2(0, 34), new Vector2(19, 19)), interact, Color.white);
            slotButtons[i] = button;
            slotViews[i] = new InventoryUI.SlotUI
            {
                slotBackground = button.image, itemImage = item, quantityText = quantity,
                selectionMarker = marker, useHudStyle = true
            };
        }

        var promptCard = LumariUi.Rect(root, "Interacción", new Vector2(1f, 0f),
            new Vector2(-171, 76), new Vector2(290, 60));
        prompt = promptCard.gameObject;
        LumariUi.PanelImage(promptCard, panel);
        if (interact != null)
            LumariUi.Image(LumariUi.Rect(promptCard, "Icono de interacción", LumariUi.Center,
                new Vector2(-108, 0), new Vector2(30, 30)), interact, Color.white).preserveAspect = true;
        promptLabel = LumariUi.Text(promptCard, "E  ·  Interactuar", 19, Color.white, new Vector2(17, 0), new Vector2(217, 45));
        promptLabel.enableAutoSizing = true;
        promptLabel.fontSizeMin = 14;
        promptLabel.fontSizeMax = 19;
        prompt.SetActive(false);

        var message = LumariUi.Rect(root, "Notificación", topRight, new Vector2(-225, -304), new Vector2(394, 84));
        toast = message.gameObject.AddComponent<CanvasGroup>();
        toast.blocksRaycasts = false;
        toast.interactable = false;
        LumariUi.PanelImage(message, panel);
        toastIcon = LumariUi.Image(LumariUi.Rect(message, "Icono", LumariUi.Center, new Vector2(-153, 0),
            new Vector2(48, 48)), null, Color.white);
        toastIcon.preserveAspect = true;
        toastTitle = LumariUi.Text(message, "NOTIFICACIÓN", 19, LumariUi.Gold, new Vector2(28, 15), new Vector2(288, 28),
            TextAlignmentOptions.MidlineLeft);
        toastBody = LumariUi.Text(message, "Progreso de exploración", 17, Color.white, new Vector2(28, -14), new Vector2(288, 36),
            TextAlignmentOptions.MidlineLeft);
        toastBody.enableAutoSizing = true;
        toastBody.fontSizeMin = 13;
        toastBody.fontSizeMax = 17;
        message.gameObject.SetActive(false);
    }

    public void Connect(LightHealthUI light, InventoryUI slots, QuestPanelUI quests,
        PlayerInventory inventory, UnityAction pause)
    {
        active = this;
        pauseButton.onClick.AddListener(pause);
        if (quests != null) quests.compactSummary = summary;
        if (light != null)
        {
            light.lightSlider = lightSlider;
            light.lightText = percentage;
            light.colorFull = new Color(0.73f, 0.53f, 1f);
            light.colorMedium = new Color(0.34f, 0.67f, 0.95f);
            light.colorLow = new Color(0.95f, 0.40f, 0.57f);
        }

        if (slots != null && inventory != null)
        {
            slots.playerInventory = inventory;
            slots.slots = slotViews;
            for (int i = 0; i < slotButtons.Length; i++)
            {
                int index = i;
                if (slotButtons[i] == null) continue;
                slotButtons[i].onClick.AddListener(() => inventory.SelectSlot(index));
            }
        }

        toastScale = toast.transform.localScale;
        toast.gameObject.SetActive(false);
        prompt.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f || prompt == null) return;
        PickupItem target = nearby.Count > 0 ? nearby[nearby.Count - 1] : null;
        NPCInteractivo npc = dialogueNearby.Count > 0 ? dialogueNearby[dialogueNearby.Count - 1] : null;
        bool show = npc != null || (target != null && target.CanCollect);
        if (prompt.activeSelf != show) prompt.SetActive(show);
        if (show)
            promptLabel.text = npc != null
                ? $"E  ·  Hablar con {npc.nombreNPC}"
                : $"E  ·  {target.itemData.itemName}";
    }

    public static void SetDialoguePrompt(NPCInteractivo npc, bool visible)
    {
        if (active == null || active.gameObject.scene != npc.gameObject.scene) return;
        if (!visible) active.dialogueNearby.Remove(npc);
        else if (!active.dialogueNearby.Contains(npc)) active.dialogueNearby.Add(npc);
    }

    void OnDestroy()
    {
        if (active == this) active = null;
    }

    public static bool SetNearby(PickupItem item, bool visible)
    {
        if (active == null) return false;
        active.nearby.Remove(item);
        if (visible) active.nearby.Add(item);
        return true;
    }

    public static bool IsFocused(PickupItem item) => active == null ||
        (active.nearby.Count > 0 && active.nearby[active.nearby.Count - 1] == item);

    public static bool Notify(string title, string body, Sprite icon = null, QuestManager.Quest quest = null)
    {
        if (active == null) return false;
        active.Enqueue(new Notice { title = title, body = body, icon = icon, quest = quest });
        return true;
    }

    void Enqueue(Notice notice)
    {
        if (SameNotice(current, notice))
        {
            current = notice;
            Assign(notice);
            return;
        }

        int existing = pending.FindIndex(queued => SameNotice(queued, notice));
        if (existing >= 0) pending[existing] = notice;
        else pending.Add(notice);
        if (showing == null) showing = StartCoroutine(ShowQueue());
    }

    static bool SameNotice(Notice a, Notice b) => a != null &&
        (b.quest != null ? a.quest == b.quest : a.title == b.title && a.body == b.body);

    void Assign(Notice notice)
    {
        toastTitle.text = notice.title.ToUpperInvariant();
        toastBody.text = notice.body;
        toastIcon.sprite = notice.icon != null ? notice.icon : defaultIcon;
        toastIcon.enabled = toastIcon.sprite != null;
    }

    IEnumerator ShowQueue()
    {
        while (pending.Count > 0)
        {
            current = pending[0];
            pending.RemoveAt(0);
            Assign(current);
            toast.gameObject.SetActive(true);
            yield return Fade(0, 1);
            Notice visible = current;
            float elapsed = 0;
            while (elapsed < duration)
            {
                if (visible != current)
                {
                    visible = current;
                    elapsed = 0;
                }
                elapsed += Time.deltaTime;
                yield return null;
            }

            current = null;
            yield return Fade(1, 0);
            toast.gameObject.SetActive(false);
        }
        showing = null;
    }

    IEnumerator Fade(float from, float to)
    {
        for (float t = 0; t < 1; t += Time.deltaTime * 5f)
        {
            toast.alpha = Mathf.SmoothStep(from, to, t);
            toast.transform.localScale = toastScale * Mathf.Lerp(0.95f, 1f, toast.alpha);
            yield return null;
        }
        toast.alpha = to;
    }
}
