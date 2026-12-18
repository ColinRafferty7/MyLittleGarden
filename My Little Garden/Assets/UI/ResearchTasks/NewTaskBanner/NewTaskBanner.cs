using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewTaskBanner : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private TextMeshProUGUI text;

    public void StartAnimation(ResearchTaskData task)
    {
        text.text = "New Task: " + task.title;
        anim.SetTrigger("Play");
    }
}
