using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Panel de misiones lateral.
///
/// SETUP:
///   1. Creá un Panel en tu Canvas (lado izquierdo).
///   2. Dentro del panel, creá un "Content" con Vertical Layout Group.
///   3. Creá un prefab de "QuestEntry" con:
///      - Image de ícono (asignarás vos)
///      - TextMeshProUGUI para nombre + contador
///      - Image de check o color de fondo
///   4. Asigná las referencias en el Inspector.
/// </summary>
public class QuestPanelUI : MonoBehaviour
{
    [Header("Referencias")]
    public QuestManager questManager;
    public Transform    questListContainer; // el Content con Vertical Layout
    public GameObject   questEntryPrefab;   // prefab de cada fila de misión

    [System.NonSerialized] public TextMeshProUGUI compactSummary;

    [Header("Audio")]
    public AudioClip questCompleteSound;
    [Range(0,1)] public float completeSoundVolume = 0.8f;

    // Entradas generadas dinámicamente
    List<QuestEntry> _entries = new List<QuestEntry>();

    // ── clase interna para cada fila ──────────────────────────────────────────
    class QuestEntry
    {
        public QuestManager.Quest quest;
        public TextMeshProUGUI    nameText;
        public TextMeshProUGUI    counterText;
        public Image              background;
        public Image              iconImage;
        public GameObject         checkMark;
    }

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        if (questManager == null)
            questManager = FindFirstObjectByType<QuestManager>();

        if (questManager == null)
        {
            Debug.LogWarning("[QuestPanelUI] No se encontró QuestManager.");
            return;
        }

        // Suscribirse a completados
        questManager.onAnyQuestCompleted.AddListener(OnQuestCompleted);

        // Construir entradas iniciales
        if (compactSummary == null) BuildEntries();
    }

    void Update()
    {
        if (compactSummary != null && questManager != null)
        {
            UpdateCompactSummary();
            return;
        }
        // Actualizar contadores cada frame
        foreach (QuestEntry entry in _entries)
            UpdateEntry(entry);
    }

    // ── builders ──────────────────────────────────────────────────────────────
    void UpdateCompactSummary()
    {
        var lines = new List<string>();
        foreach (var quest in questManager.quests)
        {
            if (string.IsNullOrWhiteSpace(quest.questName)) continue;
            string progress = quest.type == QuestManager.QuestType.Collect
                ? $"{quest.currentCount}/{quest.requiredCount}"
                : quest.completed ? "1/1" : "0/1";
            lines.Add($"{quest.questName}  ·  {progress}");
        }

        string display = string.Join("\n", lines);
        if (compactSummary.text != display) compactSummary.text = display;
    }

    void BuildEntries()
    {
        if (questEntryPrefab == null || questListContainer == null) return;

        foreach (var quest in questManager.quests)
        {
            GameObject go = Instantiate(questEntryPrefab, questListContainer);
            QuestEntry entry = new QuestEntry { quest = quest };

            // Buscar componentes en el prefab por nombre o tipo
            entry.nameText    = FindChild<TextMeshProUGUI>(go, "QuestName");
            entry.counterText = FindChild<TextMeshProUGUI>(go, "QuestCounter");
            entry.background  = go.GetComponent<Image>();
            entry.iconImage   = FindChild<Image>(go, "QuestIcon");
            entry.checkMark   = FindChildGO(go, "CheckMark");

            if (entry.checkMark != null)
                entry.checkMark.SetActive(false);

            UpdateEntry(entry);
            _entries.Add(entry);
        }
    }

    void UpdateEntry(QuestEntry entry)
    {
        var q = entry.quest;

        // Nombre
        if (entry.nameText != null)
            entry.nameText.text = q.questName;

        // Contador
        if (entry.counterText != null)
        {
            if (q.type == QuestManager.QuestType.Collect)
                entry.counterText.text = $"({q.currentCount}/{q.requiredCount})";
            else if (q.type == QuestManager.QuestType.Explore)
                entry.counterText.text = q.completed ? "(1/1)" : "(0/1)";
            else
                entry.counterText.text = q.completed ? "Completada" : "";
        }

        // Color según estado
        if (entry.background != null)
            entry.background.color = q.completed ? q.completedColor : q.pendingColor;

        if (entry.nameText != null)
            entry.nameText.color = q.completed ? q.completedColor : q.pendingColor;

        // Checkmark
        if (entry.checkMark != null)
            entry.checkMark.SetActive(q.completed);
    }

    void OnQuestCompleted(QuestManager.Quest quest)
    {
        if (questCompleteSound != null)
            AudioSource.PlayClipAtPoint(questCompleteSound,
                Camera.main != null ? Camera.main.transform.position : transform.position, completeSoundVolume);
    }

    // ── helpers ───────────────────────────────────────────────────────────────
    T FindChild<T>(GameObject parent, string name) where T : Component
    {
        Transform t = parent.transform.Find(name);
        return t != null ? t.GetComponent<T>() : parent.GetComponentInChildren<T>();
    }

    GameObject FindChildGO(GameObject parent, string name)
    {
        Transform t = parent.transform.Find(name);
        return t != null ? t.gameObject : null;
    }
}
