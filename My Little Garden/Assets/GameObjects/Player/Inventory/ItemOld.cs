using UnityEngine;
using UnityEngine.UI;

public enum ItemType
{
    NULL,
    Seed,
    WateringCan,
    Trowel,
}

public class ItemOld : MonoBehaviour
{
    [SerializeField] public string Name;
    [SerializeField] public Sprite Icon;

    public virtual void Use() { }
}
