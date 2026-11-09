using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;

    [SerializeField] private List<ResearchTask> ResearchTasks = new List<ResearchTask>();
    [SerializeField] private GameObject TaskObject;
    private int index;
    private TaskUI currentTask;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartTask(0);
    }

    public IEnumerator CompleteTask()
    {
        Debug.Log($"Completed {currentTask}");

        yield return new WaitForSeconds(1f);

        index++;
        Destroy(currentTask.gameObject);
        StartTask(index);
    }

    public void StartTask(int index)
    {
        if (index >= ResearchTasks.Count) return;
        GameObject uiObject = Instantiate(TaskObject, CanvasManager.Canvas.transform);
        uiObject.transform.SetAsFirstSibling();
        currentTask = uiObject.GetComponent<TaskUI>();
        currentTask.AssignTask(ResearchTasks[index]);
    }

    public void TaskUpdate(TaskType taskType, PlantType plantType = PlantType.NULL, ItemType itemType = ItemType.NULL)
    {
        currentTask.CheckCompletion(taskType, plantType, itemType);
    }
}
