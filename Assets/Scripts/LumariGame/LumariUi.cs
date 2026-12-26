using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

internal static class LumariUi
{
    public static readonly Color Deep = new(0.04f, 0.047f, 0.12f, 1f);
    public static readonly Color Panel = new(0.10f, 0.085f, 0.23f, 0.94f);
    public static readonly Color Gold = new(1f, 0.85f, 0.57f, 1f);
    public static readonly Vector2 Center = new(0.5f, 0.5f);

    public static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    public static RectTransform Stretch(Transform parent, string name)
    {
        var rect = Rect(parent, name, Vector2.zero, Vector2.zero, Vector2.zero);
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    public static Image Image(RectTransform rect, Sprite sprite, Color color)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static Image PanelImage(RectTransform rect, Sprite sprite)
    {
        var image = Image(rect, sprite, sprite != null ? new Color(1f, 1f, 1f, 0.94f) : Panel);
        if (sprite != null && sprite.border.sqrMagnitude > 0)
        {
            image.type = UnityEngine.UI.Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1.65f;
        }
        return image;
    }

    public static TextMeshProUGUI Text(Transform parent, string text, int size, Color color, Vector2 at,
        Vector2 dimensions, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var label = Rect(parent, "Texto", Center, at, dimensions).gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
        return label;
    }

    public static Button Button(Transform parent, string label, Vector2 anchor, Vector2 at, Vector2 size,
        UnityAction action, Sprite art = null, string objectName = null)
    {
        var rect = Rect(parent, objectName ?? (string.IsNullOrEmpty(label) ? "Casilla" : label), anchor, at, size);
        var image = Image(rect, art, Color.white);
        image.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var tint = ColorBlock.defaultColorBlock;
        tint.normalColor = art != null ? Color.white : Panel;
        tint.highlightedColor = new Color(1f, 0.88f, 1f);
        tint.pressedColor = new Color(0.75f, 0.62f, 0.93f);
        tint.selectedColor = new Color(0.93f, 0.80f, 1f);
        tint.fadeDuration = 0.13f;
        button.colors = tint;
        if (!string.IsNullOrEmpty(label))
            Text(rect, label, 21, Color.white, Vector2.zero, size - new Vector2(10, 0));
        if (action != null) button.onClick.AddListener(action);
        return button;
    }

    public static Slider Slider(RectTransform rect, bool interactive)
    {
        var background = Image(rect, null, Deep);
        background.raycastTarget = interactive;
        var range = Stretch(rect, "Rango");
        if (interactive)
        {
            range.offsetMin = new Vector2(12, 0);
            range.offsetMax = new Vector2(-12, 0);
        }

        var fill = Stretch(range, "Relleno");
        Image(fill, null, new Color(0.68f, 0.48f, 1f));
        var slider = rect.gameObject.AddComponent<Slider>();
        slider.fillRect = fill;
        slider.interactable = interactive;
        slider.value = 1;
        if (interactive)
        {
            var handle = Rect(range, "Control", Center, Vector2.zero, new Vector2(22, 24));
            slider.targetGraphic = Image(handle, null, Color.white);
            slider.handleRect = handle;
        }
        return slider;
    }

    public static void HideLegacy(GameObject panel)
    {
        var group = panel.GetComponent<CanvasGroup>();
        if (group == null) group = panel.AddComponent<CanvasGroup>();
        group.alpha = 0;
        group.blocksRaycasts = group.interactable = false;
    }
}
