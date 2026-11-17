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

    public InputAction nextAction;

    public DialogueLine[] dialogueLines;

    private int currentLine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLine = 0;
        nextAction.Enable();
        nextButton.onClick.AddListener(NextLine);
        ShowLine();
    }

    // Update is called once per frame
    void Update()
    {
        if (nextAction.triggered)
        {
            NextLine();
        }
    }

    private void ShowLine()
    {
        if (currentLine >= dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = dialogueLines[currentLine];

        characterNameText.text = line.characterName;
        dialogueText.text = line.text;
        characterImage.sprite = line.characterSprite;
    }

    private void NextLine()
    {
        currentLine++;
        ShowLine();
    }

    private void EndDialogue()
    {
        Debug.Log("Dialog dokončen.");
    }

    private void OnDisable()
    {
        nextAction.Disable();
    }
}
