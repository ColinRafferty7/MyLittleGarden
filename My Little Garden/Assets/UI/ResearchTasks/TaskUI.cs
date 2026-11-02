using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TaskUI : MonoBehaviour
{
    private ResearchTask task;
    [SerializeField] private Text Title, Description, Completion;
    [SerializeField] private Image ProgressBar;

    private int tasksCompleted;

    public void AssignTask(ResearchTask task)
    {
        this.task = task;
        UpdateUI();
    }

    public void UpdateUI()
    {
        Title.text = task.Title;
        Description.text = task.Description;
        Completion.text = $"{tasksCompleted}/{task.Amount}";
        ProgressBar.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Lerp(0f, 470f, ((float)tasksCompleted) / task.Amount));
    }

    public void CheckCompletion(TaskType taskType, PlantType plantType, ItemType itemType)
    {
        if (taskType == task.Type && plantType == task.PlantType && itemType == task.ItemType)
        {
            tasksCompleted++;
            UpdateUI();

            if (tasksCompleted >= task.Amount)
            {
                StartCoroutine(TaskManager.Instance.CompleteTask());
            }
        }
    }

    public override string ToString()
    {
        return task.Title;
    }
}
