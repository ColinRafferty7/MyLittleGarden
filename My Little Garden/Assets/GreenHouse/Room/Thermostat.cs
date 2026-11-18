using UnityEngine;

public class Thermostat : MonoBehaviour, IInteractive
{
    [SerializeField] private Room room;

    public void View()
    {

    }

    public void Unview()
    {

    }

    public void Interact(ItemData item)
    {
        room.ChangeTargetTemp(1f);
    }
}
