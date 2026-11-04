using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    [Serializable]
    public struct Menu
    {
        public string name;
        public GameObject obj;
    }

    public struct ItemEntry
    {
        public ItemData data;
        public int quantity;
    }

    [SerializeField] private Animator uiAnim;
    [SerializeField] private Menu[] menus;
    private Dictionary<string, GameObject> inventoryMenus = new Dictionary<string, GameObject>();
    private GameObject currentMenu;

    private bool inventoryOpen = false;

    private List<ItemEntry> tools = new List<ItemEntry>();
    [SerializeField] private GameObject InventoryCard;

    void Awake()
    {
        foreach (Menu menu in menus)
        {
            inventoryMenus.Add(menu.name, menu.obj);
            menu.obj.SetActive(false);
        }

        currentMenu = inventoryMenus["Seeds"];
        currentMenu.SetActive(true);
    }

    void Start()
    {
        ItemEntry trowel;
        trowel.data = ItemRegistry.Instance.GetItemData("trowel");
        trowel.quantity = 1;
        tools.Add(trowel);
        UpdateInventoryUI();
    }

    private void UpdateInventoryUI()
    {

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

    public void SwitchMenu(string name)
    {
        currentMenu.SetActive(false);
        currentMenu = inventoryMenus[name];
        currentMenu.SetActive(true);
    }
}
