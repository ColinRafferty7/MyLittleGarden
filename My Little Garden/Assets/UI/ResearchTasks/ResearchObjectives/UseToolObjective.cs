using UnityEngine;

[CreateAssetMenu(fileName = "Use Tool", menuName = "Research Objectives/Use Tool")]
public class UseToolObjective : ResearchObjective
{
    public string goal_Tool;

    public UseToolObjective(string toolID, int amount)
    {
        goal_Tool = toolID;
        goal_Amount = amount;
    }

    public override bool IsCompleted()
    {
        return current_Amount >= goal_Amount; 
    }

    public override void ProcessEvent(EventData data)
    {
        if (data.tool == goal_Tool)
        {
            current_Amount++;
            Debug.Log("Processing: " + data.tool);
        }
    }
}
