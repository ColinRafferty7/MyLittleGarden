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

    public List<GameObject> inventory;
    public List<HotbarUI> hotbar = new List<HotbarUI>();
    private int inventIndex = 0;
    private GameObject activeItem;

    [SerializeField] private GameObject hotbarUI;
    [SerializeField] private Animator uiAnim;

    [SerializeField] private Menu[] menus;
    private Dictionary<string, GameObject> inventoryMenus = new Dictionary<string, GameObject>();
    private GameObject currentMenu;

    private bool inventoryOpen = false;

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
        activeItem = inventory[0];

        for (int i = 0; i < inventory.Count; i++)
        {
            GameObject item = inventory[i];
            HotbarUI ui = Instantiate(hotbarUI, CanvasManager.Canvas.transform).GetComponent<HotbarUI>();
            ui.AssignItem(item.GetComponent<ItemOld>());
            ui.gameObject.GetComponent<RectTransform>().anchoredPosition += new Vector2(200f * (i - (inventory.Count - 1f) / 2f), (i == 0) ? 50f : 0f);
            hotbar.Add(ui);
        }
        
        SetInventoryItem(0);
    }



    public ItemOld GetActiveItem()
    {
        return activeItem.GetComponent<ItemOld>();
    }

    public void SetInventoryItem(int position)
    {
        activeItem.SetActive(false);
        hotbar[inventIndex].gameObject.GetComponent<RectTransform>().anchoredPosition -= new Vector2(0f, 70f);

        activeItem = inventory[position];
        activeItem.SetActive(true);
        hotbar[position].gameObject.GetComponent<RectTransform>().anchoredPosition += new Vector2(0f, 70f);


        inventIndex = position;
    }

    public void ChangeInventoryItem(int delta)
    {
        int position = inventIndex + delta;
        if (position >= inventory.Count) position = 0;
        else if (position < 0) position = inventory.Count - 1;

        SetInventoryItem(position);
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
