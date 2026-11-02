using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HotbarUI : MonoBehaviour
{
    [SerializeField] private GameObject uiObject;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private Image image;
    private ItemOld item;

    public void AssignItem(ItemOld item)
    {
        this.item = item;
        UpdateUI();
    }

    public void UpdateUI()
    {
        itemName.text = item.Name;
        image.sprite = item.Icon;
    }
}
