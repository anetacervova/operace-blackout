using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public TMP_Text characterNameText;
    public TMP_Text dialogueText;
    public Image characterImage;
    public Button nextButton;
    public GameObject dialoguePanel;

    public InputAction nextAction;

    public DialogueData dialogueData;

    private int currentLine;
    private bool dialogueActive;

    void Start()
    {
        currentLine = 0;
        dialogueActive = false;

        dialoguePanel.SetActive(false);

        nextButton.onClick.AddListener(NextLine);
    }

    public void BeginDialogue()
    {
        currentLine = 0;
        dialogueActive = true;

        dialoguePanel.SetActive(true);
        nextAction.Enable();

        ShowLine();
    }

    void Update()
    {
        if (dialogueActive && nextAction.triggered)
        {
            NextLine();
        }
    }

    private void ShowLine()
    {
        if (currentLine >= dialogueData.lines.Count)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = dialogueData.lines[currentLine];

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
        nextAction.Disable();

        Debug.Log("Dialog dokončen.");
    }

    private void OnDisable()
    {
        nextAction.Disable();
    }

    private void OnDestroy()
    {
        nextButton.onClick.RemoveListener(NextLine);
    }
}
