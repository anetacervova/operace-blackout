using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TerminalIntro : MonoBehaviour
{
    [SerializeField] private TMP_Text terminalText;
    [SerializeField] private GameObject terminalImage;

    [SerializeField] private float characterDelay = 0.04f;
    [SerializeField] private float lineDelay = 2f;
    [SerializeField] private float cursorBlinkInterval = 0.5f;
    [SerializeField] private float startDelay = 1f;

    public event Action OnTerminalCompleted;

    private readonly string[] lines =
    {
        "Nouzový restart systému... OK",
        "Kontrola globální rozvodné sítě... CHYBA",
        "Stav energie: 0,001 % (Kritický stav)",
        "Načítání databáze \"Fyzika_a_Elektřina.db\"... SOUBOR NENALEZEN",
        "Spouštím záchranný modul umělé inteligence J.I.S.K.R.A."
    };

    private const string CursorVisible = "<alpha=#FF>▬";
    private const string CursorInvisible = "<alpha=#00>▬";

    private string displayedText = "";
    private bool cursorVisible = true;
    private bool initialized;
    private bool isPlaying;
    private Coroutine cursorCoroutine;

    private void Awake()
    {
        if (terminalText == null || terminalImage == null)
        {
            Debug.LogError("TerminalIntro: Chybí reference v Inspectoru.", this);
            enabled = false;
            return;
        }

        initialized = true;
        terminalText.text = "";
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        cursorCoroutine = null;
        isPlaying = false;
        cursorVisible = true;
    }

    public void Play()
    {
        if (!initialized)
        {
            Debug.LogError("TerminalIntro: není inicializovaný (chybí reference v Inspectoru).", this);
            return;
        }

        if (isPlaying)
        {
            Debug.LogWarning("TerminalIntro: animace už běží.", this);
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

        terminalImage.SetActive(false);
        terminalText.gameObject.SetActive(false);

        isPlaying = false;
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
        terminalText.text = displayedText + (cursorVisible ? CursorVisible : CursorInvisible);
    }
}