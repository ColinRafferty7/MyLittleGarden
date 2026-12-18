using UnityEngine;

[CreateAssetMenu(fileName = "Plant Growth", menuName = "Research Objectives/Plant Growth")]
public class PlantGrowthObjective : ResearchObjective
{
    public string goal_Plant;
    public Plant.GrowthStage goal_Stage;

    public PlantGrowthObjective(string plantID, int amount)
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
        if (data.plant == goal_Plant)
        {
            current_Amount++;
        }
    }
}
