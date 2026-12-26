using System.Collections;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[DefaultExecutionOrder(-40)]
public class TutorialOverlay : MonoBehaviour
{
    public GameObject tutorialPanel;
    [Min(0f)] public float maxDisplayTime = 15f;
    [Min(0f)] public float fadeOutDuration = 1.2f;
    public Image keyW, keyA, keyS, keyD, keySpace, keyShift;
    public Sprite spritePending, spriteCompleted;
    public Color colorPending = Color.white;
    public Color colorCompleted = new(0.48f, 0.43f, 0.61f, 0.55f);
    public AudioClip keyPressSound, tutorialCompleteSound;
    [Range(0, 1)] public float keyPressSoundVolume = 0.5f;
    [Range(0, 1)] public float completeSoundVolume = 0.7f;

    [SerializeField] Sprite lessonCard, lessonKey;
    [SerializeField] bool requireMovement;
    [SerializeField] QuestManager quests;
    [SerializeField] SistemaDialogo dialogue;
    [SerializeField] string controlsQuest, dialogueQuest;

    bool w, a, s, d, space, shift, finished;
    bool conversationCompleted;
    float elapsed;
    CanvasGroup group;
    ThirdPersonController player;
    StarterAssetsInputs input;
    int lastJump;
    Vector2 keyboardMove;
    bool jumpHeld, sprintHeld;

    void Start()
    {
        if (tutorialPanel == null)
        {
            if (transform is RectTransform && lessonCard != null) BuildLesson();
            else tutorialPanel = gameObject;
        }

        group = tutorialPanel.GetComponent<CanvasGroup>();
        if (group == null) group = tutorialPanel.AddComponent<CanvasGroup>();
        group.alpha = 1f;
        group.blocksRaycasts = false;
        tutorialPanel.SetActive(true);

        if (requireMovement)
        {
            if (EventSystem.current == null)
            {
                var uiInput = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                uiInput.transform.SetParent(transform, false);
            }
            player = FindFirstObjectByType<ThirdPersonController>();
            if (player != null)
            {
                input = player.GetComponent<StarterAssetsInputs>();
                lastJump = player.JumpCount;
            }
        }
        if (dialogue != null) dialogue.ConversacionCompletada += CompleteConversation;
        foreach (var key in new[] { keyW, keyA, keyS, keyD, keySpace, keyShift })
            SetKeyState(key, false);
    }

    void OnDestroy()
    {
        if (dialogue != null) dialogue.ConversacionCompletada -= CompleteConversation;
    }

    void Update()
    {
        if (!requireMovement || input == null || Time.timeScale == 0f) return;
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Feed the existing controller in this scene even when PlayerInput
        // is paired with a different device.
        Vector2 move = new(
            (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
            (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
        if (move != Vector2.zero || (keyboardMove != Vector2.zero && input.move == keyboardMove))
            input.MoveInput(move);
        keyboardMove = move;

        bool jump = keyboard.spaceKey.isPressed;
        if (jump != jumpHeld) input.JumpInput(jump);
        jumpHeld = jump;

        bool sprint = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        if (sprint || sprintHeld) input.SprintInput(sprint);
        sprintHeld = sprint;
    }

    void LateUpdate()
    {
        if (finished || Time.timeScale == 0f) return;

        var keyboard = Keyboard.current;
        if (keyboard != null && (!requireMovement || (player != null && input != null)))
        {
            if (requireMovement)
            {
                Mark(ref w, keyboard.wKey.isPressed || keyboard.wKey.wasPressedThisFrame, keyW);
                Mark(ref a, keyboard.aKey.isPressed || keyboard.aKey.wasPressedThisFrame, keyA);
                Mark(ref s, keyboard.sKey.isPressed || keyboard.sKey.wasPressedThisFrame, keyS);
                Mark(ref d, keyboard.dKey.isPressed || keyboard.dKey.wasPressedThisFrame, keyD);
                Mark(ref shift, (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed)
                    && input.sprint && input.move != Vector2.zero, keyShift);

                if (player.JumpCount != lastJump)
                {
                    lastJump = player.JumpCount;
                    Mark(ref space, keyboard.spaceKey.isPressed || keyboard.spaceKey.wasPressedThisFrame, keySpace);
                }
            }
            else
            {
                Mark(ref w, keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame, keyW);
                Mark(ref a, keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame, keyA);
                Mark(ref s, keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame, keyS);
                Mark(ref d, keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame, keyD);
                Mark(ref space, keyboard.spaceKey.wasPressedThisFrame, keySpace);
                Mark(ref shift, keyboard.leftShiftKey.wasPressedThisFrame || keyboard.rightShiftKey.wasPressedThisFrame, keyShift);
            }
        }

        elapsed += Time.deltaTime;
        bool complete = w && a && s && d && space && shift;
        if (!complete && (maxDisplayTime <= 0 || elapsed < maxDisplayTime)) return;

        finished = true;
        if (complete)
        {
            if (quests != null && !string.IsNullOrEmpty(controlsQuest))
                quests.CompleteBooleanQuest(controlsQuest);
            PlaySound(tutorialCompleteSound, completeSoundVolume);
            if (requireMovement && !conversationCompleted)
                ForestHud.Notify("Controles completados", "Acércate a una criatura y pulsa E.");
        }
        StartCoroutine(FadeOut());
    }

    void CompleteConversation(NPCInteractivo npc)
    {
        if (conversationCompleted || quests == null || string.IsNullOrEmpty(dialogueQuest)) return;
        conversationCompleted = true;
        quests.CompleteBooleanQuest(dialogueQuest);
        PlaySound(tutorialCompleteSound, completeSoundVolume);
        if (npc != null) ForestHud.Notify("Objetivo completado", $"Conversaste con {npc.nombreNPC}.");
    }

    void Mark(ref bool flag, bool performed, Image key)
    {
        if (flag || !performed) return;
        flag = true;
        SetKeyState(key, true);
        PlaySound(keyPressSound, keyPressSoundVolume);
    }

    void SetKeyState(Image key, bool completed)
    {
        if (key == null) return;
        Sprite sprite = completed ? spriteCompleted : spritePending;
        if (sprite != null) key.sprite = sprite;
        key.color = completed ? colorCompleted : colorPending;
        var label = key.GetComponentInChildren<TMPro.TMP_Text>();
        if (lessonCard != null && label != null)
            label.color = completed ? new Color(0.71f, 0.68f, 0.80f, 0.65f) : LumariUi.Gold;
    }

    void PlaySound(AudioClip clip, float volume)
    {
        if (clip == null) return;
        Camera camera = Camera.main;
        AudioSource.PlayClipAtPoint(clip, camera != null ? camera.transform.position : transform.position, volume);
    }

    void BuildLesson()
    {
        var card = LumariUi.Rect(transform, "Tutorial de controles", new Vector2(0, 1),
            new Vector2(263, -237), new Vector2(464, 156));
        tutorialPanel = card.gameObject;
        int pauseIndex = transform.Find("Pausa LÚMARI") != null
            ? transform.Find("Pausa LÚMARI").GetSiblingIndex() : card.GetSiblingIndex();
        card.SetSiblingIndex(pauseIndex);
        LumariUi.PanelImage(card, lessonCard);
        var top = new Vector2(0, 40);
        LumariUi.Text(card, "CONTROLES", 24, LumariUi.Gold, top, new Vector2(395, 32));
        keyW = BuildKey(card, "W", -173, 40);
        keyA = BuildKey(card, "A", -126, 40);
        keyS = BuildKey(card, "S", -79, 40);
        keyD = BuildKey(card, "D", -32, 40);
        keySpace = BuildKey(card, "Espacio", 61, 102);
        keyShift = BuildKey(card, "Shift", 167, 83);
        LumariUi.Text(card, "Caminar", 17, Color.white, new Vector2(-103, -47), new Vector2(185, 24));
        LumariUi.Text(card, "Saltar", 17, Color.white, new Vector2(61, -47), new Vector2(90, 24));
        LumariUi.Text(card, "Correr", 17, Color.white, new Vector2(167, -47), new Vector2(82, 24));
    }

    Image BuildKey(RectTransform card, string label, float x, float width)
    {
        var rect = LumariUi.Rect(card, label, LumariUi.Center, new Vector2(x, -6), new Vector2(width, 50));
        var image = LumariUi.Image(rect, lessonKey, Color.white);
        LumariUi.Text(rect, label, 20, LumariUi.Gold, Vector2.zero, new Vector2(width, 44));
        return image;
    }

    IEnumerator FadeOut()
    {
        for (float time = 0f; time < fadeOutDuration; time += Time.deltaTime)
        {
            group.alpha = 1f - time / fadeOutDuration;
            yield return null;
        }
        group.alpha = 0f;
        tutorialPanel.SetActive(false);
    }
}
