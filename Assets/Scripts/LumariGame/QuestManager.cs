using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Gestiona todas las misiones del juego.
/// Soporta:
///   - Misiones de recolección (contador X/total)
///   - Misiones de exploración (visitar zonas)
///   - Misiones booleanas simples
/// </summary>
public class QuestManager : MonoBehaviour
{
    [System.Serializable]
    public enum QuestType { Collect, Explore, Boolean }

    [System.Serializable]
    public class Quest
    {
        [Tooltip("Nombre de la misión")]
        public string questName = "Nueva misión";

        [Tooltip("Descripción visible en el panel")]
        [TextArea] public string description = "Descripción de la misión";

        public QuestType type = QuestType.Collect;

        [Tooltip("Tag del objeto a recolectar (para tipo Collect)")]
        public string collectTag = "";

        [Tooltip("Nombre de la zona a visitar (para tipo Explore — debe coincidir con ExplorationZone.zoneName)")]
        public string zoneNameToVisit = "";

        [Tooltip("Cantidad necesaria (para Collect)")]
        public int requiredCount = 5;

        [HideInInspector] public int currentCount = 0;
        [HideInInspector] public bool completed = false;

        [Header("Colores")]
        public Color pendingColor  = new Color(0.9f, 0.9f, 0.9f);
        public Color completedColor = new Color(0.3f, 1f, 0.4f);

        [Header("Eventos")]
        public UnityEvent onCompleted;
    }

    [Header("Misiones")]
    public List<Quest> quests = new List<Quest>();

    [Header("Audio")]
    public AudioClip questCompleteSound;
    [Range(0, 1)] public float questCompleteVolume = 0.8f;

    // Zonas registradas
    Dictionary<string, ExplorationZone> _zones = new Dictionary<string, ExplorationZone>();

    // Evento global: cualquier misión completada
    public UnityEvent<Quest> onAnyQuestCompleted;

    // ── API pública ───────────────────────────────────────────────────────────

    /// <summary>Registrar una zona (llamado por ExplorationZone.Start)</summary>
    public void RegisterZone(ExplorationZone zone)
    {
        if (!_zones.ContainsKey(zone.zoneName))
            _zones[zone.zoneName] = zone;
    }

    /// <summary>Llamado por ExplorationZone cuando el player visita la zona</summary>
    public void OnZoneVisited(string zoneName)
    {
        foreach (Quest q in quests)
        {
            if (q.completed) continue;
            if (q.type == QuestType.Explore && q.zoneNameToVisit == zoneName)
                CompleteQuest(q);
        }
    }

    /// <summary>Llamado cuando el player recoge un objeto con cierto tag</summary>
    public void OnItemCollected(string itemTag)
    {
        foreach (Quest q in quests)
        {
            if (q.completed) continue;
            if (q.type == QuestType.Collect && q.collectTag == itemTag)
            {
                q.currentCount++;
                if (q.currentCount >= q.requiredCount)
                    CompleteQuest(q);
            }
        }
    }

    /// <summary>Completar misión booleana por nombre</summary>
    public void CompleteBooleanQuest(string questName)
    {
        Quest q = quests.Find(x => x.questName == questName);
        if (q != null && !q.completed)
            CompleteQuest(q);
    }

    /// <summary>Obtener progreso de una misión (0-1)</summary>
    public float GetQuestProgress(string questName)
    {
        Quest q = quests.Find(x => x.questName == questName);
        if (q == null) return 0f;
        if (q.completed) return 1f;
        if (q.type == QuestType.Collect && q.requiredCount > 0)
            return (float)q.currentCount / q.requiredCount;
        return 0f;
    }

    // ── internals ─────────────────────────────────────────────────────────────
    void CompleteQuest(Quest q)
    {
        q.completed = true;
        q.currentCount = q.requiredCount;
        q.onCompleted?.Invoke();
        onAnyQuestCompleted?.Invoke(q);

        if (questCompleteSound != null)
            AudioSource.PlayClipAtPoint(questCompleteSound,
                Camera.main != null ? Camera.main.transform.position : transform.position, questCompleteVolume);

        Debug.Log($"[QuestManager] Misión completada: {q.questName}");
    }
}
