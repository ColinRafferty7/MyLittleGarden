using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ItemEntry
{
    public ItemData data;
    public int quantity;
    public bool inHotbar;
}

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private Animator uiAnim;
    [SerializeField] private List<InventoryTab> inventoryTabs = new List<InventoryTab>();
    private GameObject currentTab;

    private bool inventoryOpen = false;

    private Dictionary<string, ItemEntry> inventory = new Dictionary<string, ItemEntry>();
    private Dictionary<string, InventoryCardUI> inventoryCards = new Dictionary<string, InventoryCardUI>();
    [SerializeField] private HotbarCard[] hotbarCards = new HotbarCard[6];
    private HotbarCard activeHotbarCard = null;
    private GameObject activeItemModel;

    [SerializeField] private GameObject InventoryCard, Hotbar_Card, Hotbar;

    [SerializeField] private GameObject Moveables;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            AddItemToInventory(ItemRegistry.Instance.GetRandomItem());
        }
    }

    public void AddItemToInventory(ItemData item)
    {
        if (inventory.TryGetValue(item.id, out ItemEntry itemEntry))
        {
            itemEntry.quantity++;
            UpdateInventoryCard(itemEntry);
        }
        else
        {
            ItemEntry entry = new ItemEntry();
            entry.data = item;
            entry.quantity = 1;
            inventory.Add(entry.data.id, entry);
            CreateInventoryCard(entry);
        }
    }

    private void UpdateInventoryCard(ItemEntry entry)
    {
        inventoryCards[entry.data.id].SetQuantity(entry.quantity);
    }

    private void CreateInventoryCard(ItemEntry entry)
    {
        InventoryCardUI card = Instantiate(InventoryCard, inventoryTabs.FirstOrDefault(tab => tab.GetCategory() == entry.data.category).GetMenu()).GetComponent<InventoryCardUI>();
        inventoryCards.Add(entry.data.id, card);
        card.SetItemEntry(entry);
        card.SetInventory(this);
    }

    public void AddToHotbar(ItemEntry entry)
    {
        if (entry.inHotbar) return;

        HotbarCard card = hotbarCards.FirstOrDefault(card => !card.gameObject.activeSelf);
        if (!card) return;

        card.SetItemEntry(entry);
        card.transform.SetAsLastSibling();
        card.gameObject.SetActive(true);
        if (hotbarCards.Count(item => item.gameObject.activeSelf) == 1)
        {
            activeHotbarCard = card;
            activeHotbarCard.SelectItem();
        }
        entry.inHotbar = true;
    }

    public ItemData GetActiveItem()
    {
        ItemData activeItem = activeHotbarCard.entry.data;
        if (activeItem.category == ItemCategory.Tool)
        {
            activeItemModel.GetComponent<Tool>().Use();
        }
        return activeItem;
    }

    public void SetInventoryItem(int position)
    {
        int start = hotbarCards.Length - hotbarCards.Count(item => item.gameObject.activeSelf);
        HotbarCard buffer = Hotbar.transform.GetChild(start + (position - 1)).gameObject.GetComponent<HotbarCard>();
        if (buffer == activeHotbarCard) return;
        activeHotbarCard.DeselectItem();
        Destroy(activeItemModel);
        activeHotbarCard = buffer;
        activeHotbarCard.SelectItem();
        activeItemModel = Instantiate(activeHotbarCard.entry.data.model, Moveables.transform);
    }

    public void ChangeInventoryItem(int delta)
    {
        
    }

    public void ToggleInventory()
    {
        if (inventoryOpen)
        {
            uiAnim.SetTrigger("Close");
            inventoryOpen = false;
        }
        else
        {
            uiAnim.SetTrigger("Open");
            inventoryOpen = true;
        }
    }
}
