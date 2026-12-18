using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JournalTab : MonoBehaviour
{
    [SerializeField] private GameObject page;
    [SerializeField] private Sprite unselected, selected;
    private Image image;
    [SerializeField] private Color unselectedColor, selectedColor;
    [SerializeField] private TextMeshProUGUI text;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    public void Select()
    {
        image.sprite = selected;
        text.color = selectedColor;
        page.SetActive(true);
    }

    public void Deselect()
    {
        image.sprite = unselected;
        text.color = unselectedColor;
        page.SetActive(false);
    }

    public Transform GetPage()
    {
        return page.transform;
    }
}
