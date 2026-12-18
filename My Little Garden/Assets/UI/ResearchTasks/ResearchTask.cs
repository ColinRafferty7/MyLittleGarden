using System.Collections.Generic;
using UnityEngine;

public class ResearchTask
{
    private string title;
    private string description;
    public string nextTaskID;

    private Queue<ResearchObjective> objectives;
    private ResearchObjective currentObjective;

    private int rpReward;
    private int objectiveIndex = 1;
    public string id;

    public ResearchTask(ResearchTaskData data)
    {
        id = data.id;
        title = data.title;
        description = data.description;
        objectives = new Queue<ResearchObjective>(data.objectives);
        currentObjective = Object.Instantiate(objectives.Dequeue());
        rpReward = data.rpReward;
        nextTaskID = data.nextTaskID;
        Debug.Log("Setting starting objective");
    }

    public void ProcessEvent(EventData data)
    {
        currentObjective.ProcessEvent(data);
        if (currentObjective.IsCompleted())
        {
            if (objectives.TryDequeue(out ResearchObjective next))
            {
                currentObjective = Object.Instantiate(next);
                objectiveIndex++;
                Debug.Log("Starting next objective: ");
            }
            else
            {
                TaskManager.Instance.CompleteTask(this);
            }
        }
    }

    public ResearchObjective GetActiveObjective()
    {
        if (currentObjective == null) Debug.Log("No current objective");
        return (currentObjective != null) ? currentObjective : null;
    }

    public int GetReward()
    {
        return rpReward;
    }

    public override string ToString()
    {
        return title;
    }
}
