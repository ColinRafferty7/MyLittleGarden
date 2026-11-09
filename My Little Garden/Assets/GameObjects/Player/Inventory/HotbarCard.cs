using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HotbarCard : MonoBehaviour
{
    [SerializeField] private GameObject uiObject;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private Image image;
    private ItemEntry item;

    public void SetItemEntry(ItemEntry item)
    {
        this.item = item;
        UpdateUI();
    }

    public void UpdateUI()
    {
        itemName.text = item.data.itemName;
        image.sprite = item.data.icon;
    }
}
