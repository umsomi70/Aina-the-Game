 // DialogueManager.cs
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text npcNameText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Settings")]
    [SerializeField] private bool useTypewriter = true;
    [SerializeField] private float charactersPerSecond = 40f;

    [Header("Cursor")]
    [SerializeField] private bool lockCursorWhenClosed = true;

    private DialogueLine[] currentLines;
    private int currentIndex;
    private bool isTyping;
    private Coroutine typingCoroutine;

    public bool IsDialogueActive { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (dialoguePanel == null) Debug.LogError("[Dialogue] Dialogue Panel not assigned!");
        if (npcNameText == null) Debug.LogError("[Dialogue] Npc Name Text not assigned!");
        if (dialogueText == null) Debug.LogError("[Dialogue] Dialogue Text not assigned!");

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public void StartDialogue(DialogueLine[] lines)
    {
        if (lines == null || lines.Length == 0)
        {
            Debug.LogWarning("[Dialogue] StartDialogue called with no lines!");
            return;
        }

        Debug.Log($"[Dialogue] StartDialogue with {lines.Length} lines");

        currentLines = lines;
        currentIndex = 0;
        IsDialogueActive = true;

        // --- FIX 2: unlock the cursor so UI buttons can be clicked ---
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        DialogueLine line = currentLines[currentIndex];
        Debug.Log($"[Dialogue] Showing line {currentIndex}: '{line.npcName}' -> '{line.text}'");

        if (npcNameText != null)
            npcNameText.text = line.npcName;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        if (useTypewriter && dialogueText != null)
            typingCoroutine = StartCoroutine(TypeLine(line.text));
        else if (dialogueText != null)
            dialogueText.text = line.text;
    }

    private IEnumerator TypeLine(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        float delay = 1f / Mathf.Max(1f, charactersPerSecond);
        foreach (char c in text)
        {
            dialogueText.text += c;
            yield return new WaitForSecondsRealtime(delay);
        }

        isTyping = false;
        Debug.Log("[Dialogue] Finished typing line");
    }

    // Public so it appears in the Button's On Click () dropdown
    public void OnContinueClicked()
    {
        Debug.Log($"[Dialogue] Continue clicked. Active={IsDialogueActive}, isTyping={isTyping}, index={currentIndex}");

        if (!IsDialogueActive || currentLines == null)
        {
            Debug.LogWarning("[Dialogue] Continue clicked but dialogue is not active!");
            return;
        }

        // First click while typing: finish the line instantly
        if (isTyping)
        {
            Debug.Log("[Dialogue] Finishing typing instantly");
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            if (dialogueText != null)
                dialogueText.text = currentLines[currentIndex].text;

            isTyping = false;
            return;
        }

        // Advance to the next line
        currentIndex++;
        Debug.Log($"[Dialogue] Advancing to index {currentIndex} / {currentLines.Length}");

        if (currentIndex >= currentLines.Length)
            EndDialogue();
        else
            ShowCurrentLine();
    }

    public void EndDialogue()
    {
        Debug.Log("[Dialogue] EndDialogue called");
        IsDialogueActive = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        currentLines = null;
        currentIndex = 0;
        isTyping = false;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        // --- FIX 2: re-lock the cursor after dialogue ---
        if (lockCursorWhenClosed)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnDisable()
    {
        // Safety: if the object is disabled mid-dialogue, restore cursor
        if (IsDialogueActive)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            IsDialogueActive = false;
        }
    }
}