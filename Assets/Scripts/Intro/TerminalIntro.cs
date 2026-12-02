using TMPro;
using UnityEngine;
using System.Collections;

public class TerminalIntro : MonoBehaviour
{
    [SerializeField] private TMP_Text terminalText;
    [SerializeField] private DialogueManager dialogueManager;

    [SerializeField] private float characterDelay = 0.04f;
    [SerializeField] private float lineDelay = 2f;
    [SerializeField] private float cursorBlinkInterval = 0.5f;
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private GameObject terminalImage;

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
    private Coroutine cursorCoroutine;

    private IEnumerator Start()
    {
        MusicManager.Instance.PlayMusic("Intro");

        terminalText.text = "";

        yield return new WaitForSeconds(startDelay);

        cursorCoroutine = StartCoroutine(BlinkCursor());

        foreach (string line in lines)
        {
            yield return StartCoroutine(TypeLine(line));
            yield return new WaitForSeconds(lineDelay);
        }

        StopCoroutine(cursorCoroutine);

        cursorVisible = false;
        UpdateDisplay();

        terminalImage.SetActive(false);
        terminalText.gameObject.SetActive(false);

        dialogueManager.BeginDialogue();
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
