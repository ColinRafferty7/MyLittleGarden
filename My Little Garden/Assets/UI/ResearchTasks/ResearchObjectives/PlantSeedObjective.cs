using UnityEngine;

[CreateAssetMenu(fileName = "Plant Seed", menuName = "Research Objectives/Plant Seed")]
public class PlantSeedObjective : ResearchObjective
{
    public string goal_Seed;

    public PlantSeedObjective(string seedID, int amount)
    {
        goal_Seed = seedID;
        goal_Amount = amount;
    }

    public override bool IsCompleted()
    {
        return current_Amount >= goal_Amount;
    }

    public override void ProcessEvent(EventData data)
    {
        if (data.plant == goal_Seed)
        {
            current_Amount++;
        }
    }
}
