using System.Collections.Generic;
using System.Linq;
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
            Registry.Add(item.id, item);
        }
    }

    public ItemData GetItemData(string id)
    {
        Registry.TryGetValue(id, out ItemData item);
        return item;
    }

    public ItemData GetRandomItem()
    {
        return Registry.ElementAt(Random.Range(0, Registry.Count)).Value;
    }
}
