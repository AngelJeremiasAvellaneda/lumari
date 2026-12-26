using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

internal static class LumariHudRecovery
{
    [MenuItem("LUMARI/Reconectar HUD y pausa")]
    static void Restore()
    {
        var scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.path != "Assets/Scenes/Scene1_Forest.unity") return;

        var canvas = GameObject.Find("Canvas_GUI").GetComponent<Canvas>();
        var hud = canvas.transform.Find("HUD LÚMARI").GetComponent<ForestHud>();
        var overlay = canvas.transform.Find("Pausa LÚMARI").GetComponent<CanvasGroup>();
        var card = (RectTransform)overlay.transform.Find("Panel de pausa");
        var actions = card.Find("Acciones de pausa");
        var settings = card.Find("Configuración");
        var inventory = Object.FindFirstObjectByType<PlayerInventory>();
        var quests = Object.FindFirstObjectByType<QuestPanelUI>();
        var pause = canvas.GetComponent<PausaLumari>() ?? Undo.AddComponent<PausaLumari>(canvas.gameObject);
        var slots = hud.GetComponent<InventoryUI>() ?? Undo.AddComponent<InventoryUI>(hud.gameObject);
        var light = hud.GetComponent<LightHealthUI>() ?? Undo.AddComponent<LightHealthUI>(hud.gameObject);
        var hudRefs = new SerializedObject(hud);
        light.lightSlider = (Slider)hudRefs.FindProperty("lightSlider").objectReferenceValue;
        light.lightText = (TMP_Text)hudRefs.FindProperty("percentage").objectReferenceValue as TextMeshProUGUI;
        light.playerHealth = inventory.GetComponent<PlayerLightHealth>();
        slots.playerInventory = inventory;
        var refs = new SerializedObject(pause);
        Set(refs, "forestCanvas", canvas);
        Set(refs, "hud", hud);
        Set(refs, "lightHud", light);
        Set(refs, "inventoryHud", slots);
        Set(refs, "questHud", quests);
        Set(refs, "inventory", inventory);
        Set(refs, "overlay", overlay);
        Set(refs, "card", card);
        Set(refs, "actions", actions.gameObject);
        Set(refs, "settings", settings.gameObject);
        Set(refs, "continueButton", actions.Find("Continuar").GetComponent<Button>());
        Set(refs, "settingsButton", actions.Find("Configuración").GetComponent<Button>());
        Set(refs, "restartButton", actions.Find("Reiniciar").GetComponent<Button>());
        Set(refs, "mainMenuButton", actions.Find("Volver al menú principal").GetComponent<Button>());
        Set(refs, "settingsBackButton", settings.Find("Volver a pausa").GetComponent<Button>());
        Set(refs, "volume", settings.Find("Volumen").GetComponent<Slider>());
        Set(refs, "volumeReadout", settings.Find("Texto").GetComponent<TextMeshProUGUI>());
        var legacy = canvas.transform.Find("Panel_Missions");
        if (legacy != null)
        {
            var panels = refs.FindProperty("previousPanels");
            panels.arraySize = 1;
            panels.GetArrayElementAtIndex(0).objectReferenceValue = legacy.gameObject;
        }
        refs.ApplyModifiedProperties();
        EditorUtility.SetDirty(light);
        EditorUtility.SetDirty(slots);
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeObject = canvas.gameObject;
    }

    static void Set(SerializedObject component, string field, Object value) =>
        component.FindProperty(field).objectReferenceValue = value;
}
