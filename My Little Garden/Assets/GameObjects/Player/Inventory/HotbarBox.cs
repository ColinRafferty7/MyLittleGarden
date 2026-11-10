using UnityEngine;
using UnityEngine.EventSystems;

public class HotbarBox : MonoBehaviour, IDropHandler
{
    [SerializeField] private GameObject Card;

    public void OnDrop(PointerEventData eventData)
    {
        InventoryCardUI inventCard = eventData.pointerDrag.GetComponent<InventoryCardUI>();
        GameObject itemObject = Instantiate(Card, transform);
        HotbarCard hotbarCard = itemObject.GetComponent<HotbarCard>();
        hotbarCard.SetItemEntry(inventCard.entry);
        Destroy(inventCard.gameObject);
        Debug.Log("Dropped In Inventory");
    }
}
