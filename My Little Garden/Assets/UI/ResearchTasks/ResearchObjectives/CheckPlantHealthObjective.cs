using UnityEngine;

[CreateAssetMenu(fileName = "Check Plant Health", menuName = "Research Objectives/Check Plant Health")]
public class CheckPlantHealthObjective : ResearchObjective
{
    public string goal_Plant;

    public CheckPlantHealthObjective(string plantID, int amount)
    {
        goal_Plant = plantID;
        goal_Amount = amount;
    }

    public override bool IsCompleted()
    {
        return current_Amount >= goal_Amount;
    }

    public override void ProcessEvent(EventData data)
    { 
        if (goal_Plant == "any" || data.plant == goal_Plant)
        {
            current_Amount++;
        }
    }
}
