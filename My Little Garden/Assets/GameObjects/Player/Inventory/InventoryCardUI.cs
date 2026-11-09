using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryCardUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public ItemEntry entry;
    public Image image;
    public Text quantity;

    private bool drag = false;
    private Vector2 startPos;
    private RectTransform rect;

    void Awake()
    {
        rect = gameObject.GetComponent<RectTransform>();
    }

    public void SetItemEntry(ItemEntry item)
    {
        entry = item;
        UpdateIcon(item.data);
        SetQuantity(item.quantity);
    }

    public void UpdateIcon(ItemData data)
    {
        image.sprite = data.icon;
    }

    public void SetQuantity(int amount)
    {
        quantity.text = $"{amount}";
    }    

    public void SetPosition(int pos)
    {
        gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(20 + (120 * ((pos - 1) % 4)), -20 - (120 * ((pos - 1) / 4)));
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPos = rect.anchoredPosition;
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.pointerEnter.GetComponent<HotbarBox>() == null) rect.anchoredPosition = startPos;
    }
}
