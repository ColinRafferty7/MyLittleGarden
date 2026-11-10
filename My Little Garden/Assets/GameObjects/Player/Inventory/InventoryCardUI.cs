using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryCardUI : MonoBehaviour
{
    private PlayerInventory inventory;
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

    public void SetInventory(PlayerInventory inventory)
    {
        this.inventory = inventory;
    }

    public void AddToHotbar()
    {
        inventory.CreateHotbarCard(entry);
    }
}
