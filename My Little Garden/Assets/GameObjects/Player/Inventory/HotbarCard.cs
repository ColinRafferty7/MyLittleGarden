using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotbarCard : MonoBehaviour
{
    [SerializeField] private GameObject uiObject;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private Image image;
    public ItemEntry entry;

    private Vector2 startPos;
    private RectTransform rect;

    void Awake()
    {
        rect = gameObject.GetComponent<RectTransform>();
    }

    public void SetItemEntry(ItemEntry item)
    {
        this.entry = item;
        UpdateUI();
    }

    public void UpdateUI()
    {
        itemName.text = entry.data.itemName;
        image.sprite = entry.data.icon;
    }

    public void RemoveCard()
    {
        entry.inHotbar = false;
        gameObject.SetActive(false);
        transform.SetAsFirstSibling();
        DeselectItem();
    }

    public void SelectItem()
    {
        rect.localScale *= 1.2f;
    }

    public void DeselectItem()
    {
        rect.localScale /= 1.2f;
    }
}
