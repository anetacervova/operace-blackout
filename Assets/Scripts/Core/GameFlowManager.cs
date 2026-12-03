using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    public const int MissionCount = GameState.MissionCount;

    private const string MainMenuScene = "MainMenu";
    private const string IntroScene = "Intro";
    private const string QuizScene = "Quiz";
    private const string OutroScene = "Outro";

    private readonly GameState state = new GameState();
    private bool isSceneChanging;

    public IReadOnlyGameState State => state;

    public event Action<GamePhase> PhaseChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isSceneChanging = false;
    }

    public void StartNewGame()
    {
        if (isSceneChanging) return;

        state.Reset();
        GoToIntro();
    }

    public void OnIntroCompleted()
    {
        if (!CanProceed(GamePhase.Intro, nameof(OnIntroCompleted))) return;

        GoToMission(0);
    }

    public void OnMissionCompleted()
    {
        if (!CanProceed(GamePhase.Mission, nameof(OnMissionCompleted))) return;

        int next = state.CurrentMissionIndex + 1;

        if (next < MissionCount)
            GoToMission(next);
        else
            GoToQuiz();
    }
    public void OnQuizCompleted(EndingType ending)
    {
        if (!CanProceed(GamePhase.Quiz, nameof(OnQuizCompleted))) return;

        if (ending == EndingType.None)
        {
            Debug.LogError("GameFlowManager: OnQuizCompleted bylo zavoláno bez platného konce.");
            return;
        }

        state.SetEnding(ending);
        GoToOutro();
    }

    public void OnGameCompleted()
    {
        if (!CanProceed(GamePhase.Outro, nameof(OnGameCompleted))) return;

        SetPhase(GamePhase.Completed);
    }

    public void ReturnToMainMenu()
    {
        if (isSceneChanging) return;

        state.Reset();
        PhaseChanged?.Invoke(GamePhase.MainMenu);
        LoadScene(MainMenuScene);
    }

    public void SetCurrentActivity(int activityIndex, ActivityType type)
    {
        if (isSceneChanging)
        {
            Debug.LogWarning("GameFlowManager: SetCurrentActivity ignorováno, probíhá přechod scény.");
            return;
        }

        if (state.CurrentPhase != GamePhase.Mission)
        {
            Debug.LogWarning($"GameFlowManager: Aktivitu lze nastavit pouze během mise, aktuální fáze je {state.CurrentPhase}.");
            return;
        }

        state.SetActivity(activityIndex, type);
    }

    private void GoToIntro()
    {
        SetPhase(GamePhase.Intro);
        LoadScene(IntroScene);
    }

    private void GoToMission(int missionIndex)
    {
        state.StartMission(missionIndex);
        PhaseChanged?.Invoke(GamePhase.Mission);
        LoadScene($"Mission{missionIndex + 1:00}");
    }

    private void GoToQuiz()
    {
        state.StartQuiz();
        PhaseChanged?.Invoke(GamePhase.Quiz);
        LoadScene(QuizScene);
    }

    private void GoToOutro()
    {
        state.ClearActivity();
        SetPhase(GamePhase.Outro);
        LoadScene(OutroScene);
    }

    private bool CanProceed(GamePhase requiredPhase, string caller)
    {
        if (isSceneChanging)
        {
            Debug.LogWarning($"GameFlowManager: {caller} ignorováno, probíhá přechod scény.");
            return false;
        }

        if (state.CurrentPhase != requiredPhase)
        {
            Debug.LogWarning($"GameFlowManager: {caller} voláno ve fázi {state.CurrentPhase}, očekávána {requiredPhase}.");
            return false;
        }

        return true;
    }

    private void SetPhase(GamePhase phase)
    {
        state.SetPhase(phase);
        PhaseChanged?.Invoke(phase);
    }

    private void LoadScene(string sceneName)
    {
        isSceneChanging = true;

        SceneLoader loader = FindAnyObjectByType<SceneLoader>();

        if (loader != null)
            loader.LoadScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }
}