
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }

    [SerializeField] private List<ResearchTaskData> TaskData;

    private Dictionary<string, ResearchTaskData> Tasks =
        new Dictionary<string, ResearchTaskData>();

    private Dictionary<string, ResearchTask> ActiveTasks =
        new Dictionary<string, ResearchTask>();

    private Dictionary<string, ResearchTask> CompletedTasks =
        new Dictionary<string, ResearchTask>();

    [SerializeField] private NewTaskBanner banner;
    [SerializeField] private CurrentTask currentTask;

    void Awake()
    {
        Instance = this;

        foreach (ResearchTaskData task in TaskData)
        {
            Tasks.Add(task.id, task);
        }

        StartTask("getting_started");
    }

    private void OnEnable()
    {
        GameEvents.OnUseTool += HandleUseTool;
        GameEvents.OnPlantSeed += HandlePlantSeed;
        GameEvents.OnCheckPlantHealth += HandleCheckPlantHealth;

        GameEvents.OnPlantTooDry += HandlePlantTooDry;
    }

    private void OnDisable()
    {
        GameEvents.OnUseTool -= HandleUseTool;
        GameEvents.OnPlantSeed -= HandlePlantSeed;
        GameEvents.OnCheckPlantHealth -= HandleCheckPlantHealth;

        GameEvents.OnPlantTooDry -= HandlePlantTooDry;
    }

    public void StartTask(string taskID)
    {
        if (ActiveTasks.ContainsKey(taskID)) return;
        if (!Tasks.TryGetValue(taskID, out ResearchTaskData taskData)) return;

        ResearchTask task = new ResearchTask(taskData);

        ActiveTasks.Add(taskID, task);

        currentTask.SetTask(task);
        banner.StartAnimation(taskData);
    }

    public void CompleteTask(ResearchTask task)
    {
        Debug.Log("Completed " + task);

        ActiveTasks.Remove(task.id);
        CompletedTasks.Add(task.id, task);

        PlayerTokens.Instance.UpdateTokenCount(task.GetReward());

        if (!string.IsNullOrEmpty(task.nextTaskID))
        {
            StartCoroutine(WaitForTask(task.nextTaskID));
        }
    }

    private IEnumerator WaitForTask(string taskId)
    {
        Debug.Log("Before");
        yield return new WaitForSeconds(1.0f);
        Debug.Log("After");
        StartTask(taskId);
    }

    // Existing objective event handlers

    private void HandleUseTool(EventData data)
    {
        ProcessEvent(data);
    }

    private void HandlePlantSeed(EventData data)
    {
        ProcessEvent(data);
    }

    private void HandleCheckPlantHealth(EventData data)
    {
        ProcessEvent(data);
    }

    // New task-trigger event handler

    private void HandlePlantTooDry(EventData data)
    {
        foreach (ResearchTaskData task in TaskData)
        {
            if (task.trigger != ResearchTaskTrigger.PlantTooDry)
                continue;

            if (task.triggerPlant != "any" &&
                task.triggerPlant != data.plant)
                continue;

            StartTask(task.id);
        }
    }

    private void ProcessEvent(EventData data)
    {
        // Use a copy so completing a task and starting another
        // doesn't modify the collection during iteration.
        foreach (ResearchTask task in
                 new List<ResearchTask>(ActiveTasks.Values))
        {
            task.ProcessEvent(data);
        }

        currentTask.UpdateObjective();
    }
}
