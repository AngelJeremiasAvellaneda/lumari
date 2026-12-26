using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class LumariHandGripEditor
{
    const string Menu = "LUMARI/Agarre de Nilo/";
    const string ItemFolder = "Assets/Prefabs/ItemData/";
    static GameObject preview;

    static LumariHandGripEditor()
    {
        AssemblyReloadEvents.beforeAssemblyReload += ClearPreview;
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.ExitingEditMode) ClearPreview();
        };
    }

    [MenuItem(Menu + "Seleccionar agarre", false, 0)]
    static void SelectGrip()
    {
        var inventory = FindInventory();
        if (inventory != null) PrepareGrip(inventory);
    }

    [MenuItem(Menu + "Ver hongo en la mano", false, 10)]
    static void PreviewMushroom() => ShowPreview("ItemHongo.asset");

    [MenuItem(Menu + "Ver cristal en la mano", false, 11)]
    static void PreviewCrystal() => ShowPreview("ItemCristal.asset");

    [MenuItem(Menu + "Quitar vista previa", false, 12)]
    static void ClearPreview()
    {
        if (preview != null) Object.DestroyImmediate(preview);
        preview = null;
    }

    [MenuItem(Menu + "Seleccionar agarre", true)]
    [MenuItem(Menu + "Ver hongo en la mano", true)]
    [MenuItem(Menu + "Ver cristal en la mano", true)]
    static bool CanEditGrip() => FindInventory() != null;

    [MenuItem(Menu + "Quitar vista previa", true)]
    static bool CanClearPreview() => preview != null;

    static PlayerInventory FindInventory()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return null;
        var scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/Scene1_Forest.unity") return null;

        return Object.FindObjectsByType<PlayerInventory>(FindObjectsSortMode.None)
            .FirstOrDefault(inventory => inventory.gameObject.scene == scene);
    }

    static Transform PrepareGrip(PlayerInventory inventory)
    {
        var previous = inventory.handAttachPoint;
        Undo.RecordObject(inventory, "Preparar agarre de Nilo");
        var grip = inventory.EnsureHandGrip();
        if (grip == null) return null;

        if (grip != previous)
        {
            Undo.RegisterCreatedObjectUndo(grip.gameObject, "Crear agarre de Nilo");
            PrefabUtility.RecordPrefabInstancePropertyModifications(inventory);
            EditorSceneManager.MarkSceneDirty(inventory.gameObject.scene);
        }

        Selection.activeTransform = grip;
        EditorGUIUtility.PingObject(grip);
        return grip;
    }

    static void ShowPreview(string assetName)
    {
        var inventory = FindInventory();
        if (inventory == null || PrepareGrip(inventory) == null) return;

        ClearPreview();
        var item = AssetDatabase.LoadAssetAtPath<ItemData>(ItemFolder + assetName);
        preview = inventory.CreateHeldModel(item);
        if (preview == null) return;

        preview.name = "Vista previa · " + item.itemName;
        preview.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;

        var view = SceneView.lastActiveSceneView;
        if (view != null)
        {
            view.in2DMode = false;
            view.FrameSelected();
        }
    }
}
