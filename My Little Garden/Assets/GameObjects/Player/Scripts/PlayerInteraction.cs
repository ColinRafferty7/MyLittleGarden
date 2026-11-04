using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    IInteractive currentInteractable;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private GameObject interactionPopup;
    private GameObject currentPopup;

    public void View(IInteractive interactable)
    {
        if (currentInteractable != null &&  interactable == null)
        {
            currentInteractable.Unview();
            Destroy(currentPopup);
            currentInteractable = null;
        }
        if (currentInteractable != interactable)
        {
            if (currentInteractable != null)
            {
                currentInteractable.Unview();
                Destroy(currentPopup);
            }
            interactable.View();
            currentInteractable = interactable;
            
            currentPopup = Instantiate(interactionPopup, CanvasManager.WorldSpaceCamera.transform);
            currentPopup.transform.position += ((MonoBehaviour) currentInteractable).transform.position + new Vector3(0f, 0.6f, 0f);
        }
    }

    public void Interact()
    {
        if (currentInteractable == null)
        {
            return;
        }

        currentInteractable.Interact(inventory.GetActiveItem());
        //inventory.GetActiveItem().Use();
    }
}
