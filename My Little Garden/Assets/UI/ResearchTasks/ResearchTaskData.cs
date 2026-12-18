
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Research Task")]
public class ResearchTaskData : ScriptableObject
{
    public string id;
    public string title;

    [TextArea]
    public string description;

    public List<ResearchObjective> objectives;

    public int rpReward;
    public string nextTaskID;

    [Header("Task Trigger")]
    public ResearchTaskTrigger trigger;
    public string triggerPlant = "any";
}
