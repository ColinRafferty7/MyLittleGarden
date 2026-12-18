using UnityEngine;
using UnityEngine.UI;

public class InventoryTab : MonoBehaviour
{
    [SerializeField] private ItemCategory category;
    [SerializeField] private GameObject menu;
    [SerializeField] private Sprite unselected, selected;
    private Image image;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    public void Select()
    {
        image.sprite = selected;
        menu.SetActive(true);
    }

    public void Deselect()
    {
        image.sprite = unselected;
        menu.SetActive(false);
    }

    public Transform GetMenu()
    {
        return menu.transform;
    }

    public ItemCategory GetCategory()
    {
        return category;
    }
}
