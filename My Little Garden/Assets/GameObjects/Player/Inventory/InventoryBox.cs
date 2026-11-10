using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryBox : MonoBehaviour, IDropHandler
{
    [SerializeField] private GameObject Card;

    public void OnDrop(PointerEventData eventData)
    {
        HotbarCard hotbarCard = eventData.pointerDrag.GetComponent<HotbarCard>();
        GameObject itemObject = Instantiate(Card, transform);
        InventoryCardUI inventCard = itemObject.GetComponent<InventoryCardUI>();
        inventCard.SetItemEntry(hotbarCard.entry);
        Destroy(hotbarCard.gameObject);
        Debug.Log("Dropped In Inventory");
    }
}
