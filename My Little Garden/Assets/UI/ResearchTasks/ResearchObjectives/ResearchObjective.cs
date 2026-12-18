using UnityEngine;



public abstract class ResearchObjective : ScriptableObject
{
    public string title;
    public int current_Amount, goal_Amount;

    public abstract bool IsCompleted();

    public abstract void ProcessEvent(EventData data);

    public float GetCompletion()
    {
        return ((float) current_Amount) / goal_Amount;
    }
}
