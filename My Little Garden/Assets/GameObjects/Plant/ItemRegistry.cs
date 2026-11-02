using System.Collections.Generic;
using UnityEngine;

public class ItemRegistry : MonoBehaviour
{
    public static ItemRegistry Instance;
    [SerializeField] public List<ItemOld> Items;
    private Dictionary<string, ItemOld> Registry = new Dictionary<string, ItemOld>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        foreach (ItemOld item in Items)
        {
            Registry.Add(item.Name, item);
        }
    }

    public ItemOld GetItemData(string name)
    {
        Debug.Log(name);
        Registry.TryGetValue(name, out ItemOld item);
        return item;
    }
}
