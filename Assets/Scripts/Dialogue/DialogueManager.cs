using System;
using System.Collections;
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

    [Header("Vypisování textu")]
    [SerializeField] private float characterDelay = 0.03f;

    public event Action OnDialogueCompleted;

    private DialogueData currentDialogue;
    private int currentLine;
    private bool isTyping;
    private Coroutine typingCoroutine;

    public bool IsDialogueActive => currentDialogue != null;

    private void Awake()
    {
        if (!AreReferencesAssigned())
        {
            Debug.LogError("DialogueManager: Některé UI reference nejsou přiřazené v Inspectoru.", this);
            enabled = false;
            return;
        }

        dialoguePanel.SetActive(false);
        characterImage.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        nextButton.onClick.AddListener(NextLine);
        nextAction.performed += OnNextActionPerformed;
    }

    private void OnDisable()
    {
        if (nextButton != null)
            nextButton.onClick.RemoveListener(NextLine);

        nextAction.performed -= OnNextActionPerformed;

        StopTyping();
        nextAction.Disable();
        currentDialogue = null;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public bool BeginDialogue(DialogueData data)
    {
        if (!enabled)
        {
            Debug.LogError("DialogueManager: není inicializovaný nebo je vypnutý.", this);
            return false;
        }

        if (IsDialogueActive)
        {
            Debug.LogWarning("DialogueManager: dialog už běží, nový nelze spustit.", this);
            return false;
        }

        if (!IsDialogueValid(data))
            return false;

        currentDialogue = data;
        currentLine = 0;

        dialoguePanel.SetActive(true);
        characterImage.gameObject.SetActive(true);
        nextAction.Enable();
        ShowLine();

        return true;
    }

    private bool AreReferencesAssigned()
    {
        return characterNameText != null
            && dialogueText != null
            && characterImage != null
            && nextButton != null
            && dialoguePanel != null;
    }

    private bool IsDialogueValid(DialogueData data)
    {
        if (data == null)
        {
            Debug.LogError("DialogueManager: nebyla předána žádná data dialogu.", this);
            return false;
        }

        if (data.lines == null || data.lines.Count == 0)
        {
            Debug.LogError($"DialogueManager: dialog '{data.name}' neobsahuje žádné repliky.", this);
            return false;
        }

        if (data.lines.Contains(null))
        {
            Debug.LogError($"DialogueManager: dialog '{data.name}' obsahuje prázdnou repliku.", this);
            return false;
        }

        return true;
    }

    private void OnNextActionPerformed(InputAction.CallbackContext context)
    {
        NextLine();
    }

    private void ShowLine()
    {
        StopTyping();

        DialogueLine line = currentDialogue.lines[currentLine];

        characterNameText.text = line.characterName;
        characterImage.sprite = line.characterSprite;

        dialogueText.text = line.text;
        dialogueText.ForceMeshUpdate();
        dialogueText.maxVisibleCharacters = 0;

        typingCoroutine = StartCoroutine(TypeLine());
    }

    private IEnumerator TypeLine()
    {
        isTyping = true;

        int totalCharacters = dialogueText.textInfo.characterCount;

        if (characterDelay > 0f)
        {
            WaitForSeconds wait = new WaitForSeconds(characterDelay);

            for (int i = 1; i <= totalCharacters; i++)
            {
                dialogueText.maxVisibleCharacters = i;
                yield return wait;
            }
        }

        dialogueText.maxVisibleCharacters = totalCharacters;
        isTyping = false;
        typingCoroutine = null;
    }

    private void NextLine()
    {
        if (!IsDialogueActive)
            return;

        if (isTyping)
        {
            StopTyping();
            dialogueText.maxVisibleCharacters = dialogueText.textInfo.characterCount;
            return;
        }

        currentLine++;

        if (currentLine >= currentDialogue.lines.Count)
            EndDialogue();
        else
            ShowLine();
    }

    private void StopTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = null;
        isTyping = false;
    }

    private void EndDialogue()
    {
        StopTyping();
        nextAction.Disable();

        currentDialogue = null;

        OnDialogueCompleted?.Invoke();
    }

    public void HideDialogueUI()
    {
        dialoguePanel.SetActive(false);
        characterImage.gameObject.SetActive(false);
    }
}