using System.Runtime.ConstrainedExecution;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public enum InputState
    {
        Overworld,
        Menu
    }

    private PlayerMovement movement;

    [SerializeField] private CameraController camera;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private Journal journal;
    private PlayerInventory inventory;
    private InputState state = InputState.Overworld;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        playerInteraction = GetComponent<PlayerInteraction>();
        inventory = GetComponent<PlayerInventory>();
    }

    // Update is called once per frame
    void Update()
    {
        if (state == InputState.Overworld)
        {
            float hor = Input.GetAxisRaw("Horizontal");
            float ver = Input.GetAxisRaw("Vertical");

            movement.PassInput(new Vector2(hor, ver));

            ReadMouseInput();
            ReadInteractions();
            ReadInventorySwitching();
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            inventory.ToggleInventory();
            switch (state)
            {
                case InputState.Overworld:
                    SwitchState(InputState.Menu);
                    movement.PassInput(new Vector2(0f, 0f));
                    break;
                case InputState.Menu:
                    SwitchState(InputState.Overworld);
                    break;
            }
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            journal.ToggleJournal();
            switch (state)
            {
                case InputState.Overworld:
                    SwitchState(InputState.Menu);
                    movement.PassInput(new Vector2(0f, 0f));
                    break;
                case InputState.Menu:
                    SwitchState(InputState.Overworld);
                    break;
            }
        }
    }

    private void SwitchState(InputState state)
    {
        this.state = state;
        switch (state)
        {
            case InputState.Overworld:
                Cursor.lockState = CursorLockMode.Locked;
                break;
            case InputState.Menu:
                Cursor.lockState = CursorLockMode.Confined;
                break;
        }
    }

    private void ReadMouseInput()
    {
        float hor = Input.GetAxisRaw("Mouse X");
        float ver = Input.GetAxisRaw("Mouse Y");

        camera.PassInput(new Vector2(hor, ver));
    }

    private void ReadInteractions()
    {
        IInteractive interactable = camera.GetInteraction();

        playerInteraction.View(interactable);

        if (Input.GetMouseButtonDown(1))
        {
            playerInteraction.Interact();
        }
    }

    private void ReadInventorySwitching()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            inventory.SetInventoryItem(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            inventory.SetInventoryItem(2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            inventory.SetInventoryItem(3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            inventory.SetInventoryItem(4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            inventory.SetInventoryItem(5);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            inventory.SetInventoryItem(6);
        }

        if (Input.mouseScrollDelta.y > 0f)
        {
            inventory.ChangeInventoryItem(1);
        }
        if (Input.mouseScrollDelta.y < 0f)
        {
            inventory.ChangeInventoryItem(-1);
        }
    }
}
