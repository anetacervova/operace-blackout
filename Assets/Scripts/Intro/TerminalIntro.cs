using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class TerminalIntro : MonoBehaviour
{
    [Header("Terminál")]
    [SerializeField] private TMP_Text terminalText;
    [SerializeField] private GameObject terminalImage;
    [SerializeField] private GameObject skipButton;

    [Header("Nastavení textu")]
    [SerializeField] private float characterDelay = 0.04f;
    [SerializeField] private float lineDelay = 2f;
    [SerializeField] private float cursorBlinkInterval = 0.5f;
    [SerializeField] private float startDelay = 1f;

    [Header("Další komponenty")]
    [SerializeField] private PortalController portalController;
    [SerializeField] private DialogueManager dialogueManager;

    [Header("Porucha terminálu")]
    [SerializeField] private int glitchCount = 8;
    [SerializeField] private float glitchStepDelay = 0.08f;
    [SerializeField] private float blackScreenDuration = 3f;

    private const string GlitchCharacters = "▬▬▬▬░▒▓█═║#%&@/\\|";

    private const string CursorVisible = "<alpha=#FF>▬";
    private const string CursorInvisible = "<alpha=#00>▬";

    public event Action OnTerminalCompleted;
    public event Action OnIntroSequenceCompleted;

    private readonly string[] lines =
    {
        "Nouzový restart systému... OK",
        "Kontrola globální rozvodné sítě... CHYBA",
        "Stav energie: 0,001 % (Kritický stav)",
        "Načítání databáze \"Fyzika_a_Elektřina.db\"... SOUBOR NENALEZEN",
        "Spouštím záchranný modul umělé inteligence J.I.S.K.R.A."
    };

    private string displayedText = "";

    private bool cursorVisible = true;
    private bool initialized;
    private bool isPlaying;
    private bool terminalCompleted;

    private Coroutine cursorCoroutine;

    private void Awake()
    {
        if (terminalText == null ||
            terminalImage == null ||
            portalController == null ||
            dialogueManager == null)
        {
            Debug.LogError(
                "TerminalIntro: Chybí reference v Inspectoru.",
                this
            );

            enabled = false;
            return;
        }

        initialized = true;
        terminalText.text = "";

        if (skipButton != null)
            skipButton.SetActive(false);
    }

    private void OnEnable()
    {
        if (dialogueManager != null)
            dialogueManager.OnDialogueCompleted += OnIntroDialogueCompleted;
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (dialogueManager != null)
            dialogueManager.OnDialogueCompleted -= OnIntroDialogueCompleted;

        cursorCoroutine = null;
        isPlaying = false;
        cursorVisible = true;
    }

    public void Play()
    {
        if (!initialized)
        {
            Debug.LogError(
                "TerminalIntro: Není inicializovaný.",
                this
            );

            return;
        }

        if (isPlaying || terminalCompleted)
        {
            Debug.LogWarning(
                "TerminalIntro: Terminál už byl spuštěn.",
                this
            );

            return;
        }

        StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        isPlaying = true;

        displayedText = "";
        cursorVisible = true;

        terminalImage.SetActive(true);
        terminalText.gameObject.SetActive(true);
        terminalText.text = "";

        if (skipButton != null)
            skipButton.SetActive(true);

        yield return new WaitForSeconds(startDelay);

        cursorCoroutine = StartCoroutine(BlinkCursor());

        foreach (string line in lines)
        {
            yield return StartCoroutine(TypeLine(line));

            yield return new WaitForSeconds(lineDelay);
        }

        if (cursorCoroutine != null)
        {
            StopCoroutine(cursorCoroutine);
            cursorCoroutine = null;
        }

        cursorVisible = false;
        UpdateDisplay();

        yield return StartCoroutine(PlayGlitchEffect());

        terminalText.gameObject.SetActive(false);

        CompleteTerminal();
    }

    public void SkipTerminal()
    {
        if (!isPlaying || terminalCompleted)
            return;

        StopAllCoroutines();

        cursorCoroutine = null;

        terminalText.gameObject.SetActive(false);

        if (skipButton != null)
            skipButton.SetActive(false);

        if (MusicManager.Instance != null)
            MusicManager.Instance.StopMusic();

        isPlaying = false;
        CompleteTerminal();
    }

    private void CompleteTerminal()
    {
        if (terminalCompleted)
            return;

        terminalCompleted = true;
        isPlaying = false;

        if (skipButton != null)
            skipButton.SetActive(false);

        OnTerminalCompleted?.Invoke();
    }

    private IEnumerator TypeLine(string line)
    {
        foreach (char character in line)
        {
            displayedText += character;
            UpdateDisplay();

            yield return new WaitForSeconds(characterDelay);
        }

        displayedText += "\n";
        UpdateDisplay();
    }

    private IEnumerator BlinkCursor()
    {
        while (true)
        {
            cursorVisible = !cursorVisible;
            UpdateDisplay();

            yield return new WaitForSeconds(cursorBlinkInterval);
        }
    }

    private void UpdateDisplay()
    {
        terminalText.text = displayedText +
            (cursorVisible ? CursorVisible : CursorInvisible);
    }

    private IEnumerator PlayGlitchEffect()
    {
        float delay = Mathf.Max(0.01f, glitchStepDelay);

        string originalText = displayedText;

        for (int i = 0; i < glitchCount; i++)
        {
            if (i == 0)
            {
                terminalText.text = CorruptOriginalText(originalText);
            }
            else
            {
                terminalText.text = GenerateGlitchText();
            }

            yield return new WaitForSeconds(delay);

            terminalText.text = "";

            yield return new WaitForSeconds(delay);
        }

        terminalText.text = "";

        yield return null;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound2D("TerminalCollapse");

        if (MusicManager.Instance != null)
            MusicManager.Instance.StopMusic();

        yield return new WaitForSeconds(blackScreenDuration);
    }

    private string CorruptOriginalText(string original)
    {
        StringBuilder builder = new StringBuilder(original.Length);

        foreach (char character in original)
        {
            if (char.IsWhiteSpace(character) ||
                UnityEngine.Random.value > 0.3f)
            {
                builder.Append(character);
            }
            else
            {
                int index = UnityEngine.Random.Range(
                    0,
                    GlitchCharacters.Length
                );

                builder.Append(GlitchCharacters[index]);
            }
        }

        return builder.ToString();
    }

    private string GenerateGlitchText()
    {
        RectTransform rect = terminalText.rectTransform;

        int columns = Mathf.Max(
            10,
            Mathf.FloorToInt(rect.rect.width /
            (terminalText.fontSize * 0.6f))
        );

        int rows = Mathf.Max(
            3,
            Mathf.FloorToInt(rect.rect.height /
            (terminalText.fontSize * 1.2f))
        );

        char[,] grid = new char[rows, columns];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                grid[y, x] = ' ';
            }
        }

        int groups = UnityEngine.Random.Range(2, 5);

        for (int i = 0; i < groups; i++)
        {
            int x = UnityEngine.Random.Range(0, columns);
            int y = UnityEngine.Random.Range(0, rows);

            int length = UnityEngine.Random.Range(2, 7);

            for (int j = 0; j < length && x + j < columns; j++)
            {
                grid[y, x + j] = GlitchCharacters[
                    UnityEngine.Random.Range(
                        0,
                        GlitchCharacters.Length
                    )
                ];
            }
        }

        StringBuilder builder = new StringBuilder();

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                builder.Append(grid[y, x]);
            }

            if (y < rows - 1)
                builder.Append('\n');
        }

        return builder.ToString();
    }
    private void OnIntroDialogueCompleted()
    {
        StartCoroutine(PlayPortalTransition());
    }

    private IEnumerator PlayPortalTransition()
    {
        yield return StartCoroutine(
            portalController.OpenPortalRoutine()
        );

        dialogueManager.HideDialogueUI();

        Debug.Log("Přechod portálem dokončen.");

        OnIntroSequenceCompleted?.Invoke();
    }
}