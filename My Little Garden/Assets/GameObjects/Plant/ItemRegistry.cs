using System.Collections.Generic;
using UnityEngine;

public class ItemRegistry : MonoBehaviour
{
    public static ItemRegistry Instance;
    [SerializeField] public List<ItemData> Items;
    private Dictionary<string, ItemData> Registry = new Dictionary<string, ItemData>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        foreach (ItemData item in Items)
        {
            Registry.Add(item.itemName, item);
        }
    }

    public ItemData GetItemData(string name)
    {
        Debug.Log(name);
        Registry.TryGetValue(name, out ItemData item);
        return item;
    }
}
