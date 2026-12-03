using UnityEngine;

public class IntroController : MonoBehaviour
{
    [Header("Součásti úvodu")]
    [SerializeField] private TerminalIntro terminal;
    [SerializeField] private DialogueManager dialogueManager;

    [Header("Obsah")]
    [SerializeField] private DialogueData introDialogue;
    [SerializeField] private string introMusicName = "Intro";

    private bool dialogueStarted;
    private bool introCompleted;

    private void OnEnable()
    {
        if (terminal != null)
            terminal.OnTerminalCompleted += HandleTerminalCompleted;

        if (dialogueManager != null)
            dialogueManager.OnDialogueCompleted += HandleDialogueCompleted;
    }

    private void OnDisable()
    {
        if (terminal != null)
            terminal.OnTerminalCompleted -= HandleTerminalCompleted;

        if (dialogueManager != null)
            dialogueManager.OnDialogueCompleted -= HandleDialogueCompleted;
    }

    private void Start()
    {
        if (terminal == null || dialogueManager == null || introDialogue == null)
        {
            Debug.LogError("IntroController: chybí reference v Inspectoru (terminal, dialogueManager nebo introDialogue).", this);
            enabled = false;
            return;
        }

        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayMusic(introMusicName);
        else
            Debug.LogWarning("IntroController: MusicManager neexistuje, hudba se nespustí.", this);

        terminal.Play();
    }

    private void HandleTerminalCompleted()
    {
        dialogueStarted = true;

        if (!dialogueManager.BeginDialogue(introDialogue))
        {
            dialogueStarted = false;
            Debug.LogError("IntroController: úvodní dialog se nepodařilo spustit, intro se nedokončí.", this);
        }
    }

    private void HandleDialogueCompleted()
    {
        if (!dialogueStarted || introCompleted)
            return;

        introCompleted = true;

        if (GameFlowManager.Instance == null)
        {
            Debug.LogError("IntroController: GameFlowManager neexistuje. Hru je potřeba spustit od scény MainMenu.", this);
            return;
        }

        GameFlowManager.Instance.OnIntroCompleted();
    }
}