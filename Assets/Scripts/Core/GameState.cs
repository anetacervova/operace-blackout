using System;

public enum GamePhase
{
    MainMenu,
    Intro,
    Mission,
    Quiz,
    Outro,
    Completed
}

public enum ActivityType
{
    None,
    Dialogue,
    Task,
    Quiz
}

public enum EndingType
{
    None,
    Gold,
    Silver,
    Bronze
}

public interface IReadOnlyGameState
{
    GamePhase CurrentPhase { get; }
    int CurrentMissionIndex { get; } 
    int CurrentActivityIndex { get; }
    ActivityType CurrentActivityType { get; }
    EndingType CurrentEnding { get; }
}

public class GameState : IReadOnlyGameState
{
    public const int NoIndex = -1;
    public const int MissionCount = 6;

    public GamePhase CurrentPhase { get; private set; } = GamePhase.MainMenu;
    public int CurrentMissionIndex { get; private set; } = NoIndex;
    public int CurrentActivityIndex { get; private set; } = NoIndex;
    public ActivityType CurrentActivityType { get; private set; } = ActivityType.None;
    public EndingType CurrentEnding { get; private set; } = EndingType.None;

    public void Reset()
    {
        CurrentPhase = GamePhase.MainMenu;
        CurrentMissionIndex = NoIndex;
        ClearActivity();
        CurrentEnding = EndingType.None;
    }

    public void SetPhase(GamePhase phase)
    {
        CurrentPhase = phase;
    }

    public void StartMission(int missionIndex)
    {
        if (missionIndex < 0 || missionIndex >= MissionCount)
            throw new ArgumentOutOfRangeException(
                nameof(missionIndex),
                $"Index mise musí být 0 až {MissionCount - 1}, ale bylo {missionIndex}.");

        CurrentPhase = GamePhase.Mission;
        CurrentMissionIndex = missionIndex;
        ClearActivity();
    }

    public void StartQuiz()
    {
        CurrentPhase = GamePhase.Quiz;
        CurrentMissionIndex = NoIndex;
        CurrentActivityIndex = 0;
        CurrentActivityType = ActivityType.Quiz;
    }

    public void SetActivity(int activityIndex, ActivityType type)
    {
        if (activityIndex < 0)
            throw new ArgumentOutOfRangeException(
                nameof(activityIndex), "Index aktivity nesmí být záporný. K vymazání použij ClearActivity().");

        if (type != ActivityType.Dialogue && type != ActivityType.Task)
            throw new ArgumentException(
                $"V misi lze nastavit pouze Dialogue nebo Task, ne {type}.", nameof(type));

        CurrentActivityIndex = activityIndex;
        CurrentActivityType = type;
    }

    public void ClearActivity()
    {
        CurrentActivityIndex = NoIndex;
        CurrentActivityType = ActivityType.None;
    }

    public void SetEnding(EndingType ending)
    {
        CurrentEnding = ending;
    }
}