using TMPro;
using UnityEngine;

public class CurrentTask : MonoBehaviour
{
    private ResearchTask setTask;
    [SerializeField] private TextMeshProUGUI title, objective, quantity;
    [SerializeField] private RectTransform completionBar;

    public void SetTask(ResearchTask task)
    {
        setTask = task;
        title.text = task.ToString();
        objective.text = task.GetActiveObjective().title;
        completionBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 50);
        quantity.text = $"{task.GetActiveObjective().current_Amount}/{task.GetActiveObjective().goal_Amount}";
    }

    public void UpdateObjective()
    {
        objective.text = setTask.GetActiveObjective().title;
        completionBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 1750f * setTask.GetActiveObjective().GetCompletion());
        quantity.text = $"{setTask.GetActiveObjective().current_Amount}/{setTask.GetActiveObjective().goal_Amount}";

    }
}
