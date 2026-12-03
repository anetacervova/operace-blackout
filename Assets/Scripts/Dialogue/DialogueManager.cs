using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text characterNameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Image characterImage;
    [SerializeField] private Button nextButton;
    [SerializeField] private GameObject dialoguePanel;

    [Header("Ovládání")]
    [SerializeField] private InputAction nextAction;

    public event Action OnDialogueCompleted;

    private DialogueData currentDialogue;
    private int currentLine;
    private bool dialogueActive;
    private bool initialized;

    public bool IsDialogueActive => dialogueActive;

    private void Awake()
    {
        if (characterNameText == null ||
            dialogueText == null ||
            characterImage == null ||
            nextButton == null ||
            dialoguePanel == null)
        {
            Debug.LogError("DialogueManager: Některé UI reference nejsou přiřazené v Inspectoru.", this);
            enabled = false;
            return;
        }

        initialized = true;
        dialoguePanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (!initialized) return;

        nextButton.onClick.AddListener(NextLine);
    }

    private void OnDisable()
    {
        nextAction.Disable();
        dialogueActive = false;
        currentDialogue = null;

        if (nextButton != null)
            nextButton.onClick.RemoveListener(NextLine);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (dialogueActive && nextAction.triggered)
        {
            NextLine();
        }
    }

    public bool BeginDialogue(DialogueData data)
    {
        if (!initialized)
        {
            Debug.LogError("DialogueManager: není inicializovaný (chybí UI reference v Inspectoru).", this);
            return false;
        }

        if (dialogueActive)
        {
            Debug.LogWarning("DialogueManager: dialog už běží, nový nelze spustit.", this);
            return false;
        }

        if (data == null)
        {
            Debug.LogError("DialogueManager: nebyla předána žádná data dialogu (null).", this);
            return false;
        }

        if (data.lines == null || data.lines.Count == 0)
        {
            Debug.LogError($"DialogueManager: dialog '{data.name}' neobsahuje žádné repliky.", this);
            return false;
        }

        for (int i = 0; i < data.lines.Count; i++)
        {
            if (data.lines[i] == null)
            {
                Debug.LogError($"DialogueManager: replika {i} v dialogu '{data.name}' je null.", this);
                return false;
            }
        }

        currentDialogue = data;
        currentLine = 0;
        dialogueActive = true;

        dialoguePanel.SetActive(true);
        nextAction.Enable();

        ShowLine();
        return true;
    }

    private void ShowLine()
    {
        if (currentLine >= currentDialogue.lines.Count)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = currentDialogue.lines[currentLine];

        if (line == null)
        {
            Debug.LogError(
                $"DialogueManager: replika {currentLine} v dialogu '{currentDialogue.name}' je null. Dialog se ukončí.",
                this);
            EndDialogue();
            return;
        }

        characterNameText.text = line.characterName;
        dialogueText.text = line.text;
        characterImage.sprite = line.characterSprite;
    }

    private void NextLine()
    {
        if (!dialogueActive)
            return;

        currentLine++;
        ShowLine();
    }

    private void EndDialogue()
    {
        dialogueActive = false;
        currentDialogue = null;
        nextAction.Disable();
        dialoguePanel.SetActive(false);

        OnDialogueCompleted?.Invoke();
    }
}