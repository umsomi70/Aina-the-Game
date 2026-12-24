 // NPCDialogueTrigger.cs
using UnityEngine;

public class NPCDialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueLine[] dialogueLines;
    [SerializeField] private bool triggerOnStart = false;

    private void Start()
    {
        if (triggerOnStart)
            TriggerDialogue();
    }

    public void TriggerDialogue()
    {
        if (DialogueManager.Instance.IsDialogueActive) return;
        DialogueManager.Instance.StartDialogue(dialogueLines);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            TriggerDialogue();
    }
}
