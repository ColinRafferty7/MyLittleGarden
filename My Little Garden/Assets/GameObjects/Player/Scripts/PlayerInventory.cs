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
    [Serializable]
    public struct Menu
    {
        public ItemCategory category;
        public GameObject obj;
    }

    [SerializeField] private Animator uiAnim;
    [SerializeField] private Menu[] tabs;
    private Dictionary<ItemCategory, GameObject> inventoryTabs = new Dictionary<ItemCategory, GameObject>();
    private GameObject currentTab;

    private bool inventoryOpen = false;

    private Dictionary<string, ItemEntry> inventory = new Dictionary<string, ItemEntry>();
    private Dictionary<string, InventoryCardUI> inventoryCards = new Dictionary<string, InventoryCardUI>();
    [SerializeField] private HotbarCard[] hotbarCards = new HotbarCard[6];
    private HotbarCard activeHotbarCard = null;
    private GameObject activeItemModel;

    [SerializeField] private GameObject InventoryCard, Hotbar_Card, Hotbar;

    [SerializeField] private GameObject Moveables;

    void Awake()
    {
        foreach (Menu menu in tabs)
        {
            inventoryTabs.Add(menu.category, menu.obj);
            menu.obj.SetActive(false);
        }

        currentTab = inventoryTabs[ItemCategory.Tool];
        currentTab.SetActive(true);
    }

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
            Debug.Log($"Increasing Quantity To: {itemEntry.quantity}");
            UpdateInventoryCard(itemEntry);
        }
        else
        {
            ItemEntry entry = new ItemEntry();
            entry.data = item;
            entry.quantity = 1;
            inventory.Add(entry.data.id, entry);
            Debug.Log("Creating new Seed Entry");
            CreateInventoryCard(entry);
        }
    }

    private void UpdateInventoryCard(ItemEntry entry)
    {
        inventoryCards[entry.data.id].SetQuantity(entry.quantity);
    }

    private void CreateInventoryCard(ItemEntry entry)
    {
        InventoryCardUI card = Instantiate(InventoryCard, inventoryTabs[entry.data.category].transform).GetComponent<InventoryCardUI>();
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

    public void SwitchMenu(int val)
    {
        ItemCategory category = (ItemCategory) val;
        currentTab.SetActive(false);
        currentTab = inventoryTabs[category];
        currentTab.SetActive(true);
    }
}
