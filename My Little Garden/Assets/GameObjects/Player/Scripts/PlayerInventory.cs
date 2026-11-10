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

    [SerializeField] private GameObject InventoryCard, Hotbar_Card, Hotbar;

    void Awake()
    {
        foreach (Menu menu in tabs)
        {
            inventoryTabs.Add(menu.category, menu.obj);
            menu.obj.SetActive(false);
        }

        currentTab = inventoryTabs[ItemCategory.Seed];
        currentTab.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            int random = UnityEngine.Random.Range(0, 5);
            switch (random)
            {
                case 0:
                    AddItemToInventory(ItemRegistry.Instance.GetItemData("tomato_seed"));
                    break;
                case 1:
                    AddItemToInventory(ItemRegistry.Instance.GetItemData("cucumber_seed"));
                    break;
                case 2:
                    AddItemToInventory(ItemRegistry.Instance.GetItemData("test1"));
                    break;
                case 3:
                    AddItemToInventory(ItemRegistry.Instance.GetItemData("test2"));
                    break;
                case 4:
                    AddItemToInventory(ItemRegistry.Instance.GetItemData("test3"));
                    break;
            }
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

    public void CreateHotbarCard(ItemEntry entry)
    {
        if (entry.inHotbar) return;

        HotbarCard card = Instantiate(Hotbar_Card, Hotbar.transform).GetComponent<HotbarCard>();
        card.SetItemEntry(entry);

        entry.inHotbar = true;
    }

    public Item GetActiveItem()
    {
        return null;
    }

    public void SetInventoryItem(int position)
    {
        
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
