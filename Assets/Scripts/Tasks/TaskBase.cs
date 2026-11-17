using UnityEngine;

public abstract class TaskBase : MonoBehaviour
{
    public bool IsCompleted { get; protected set; }

    public abstract void StartTask();
}
