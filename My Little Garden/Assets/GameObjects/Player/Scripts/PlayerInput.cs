using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private PlayerMovement movement;

    [SerializeField] private CameraController camera;
    
    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        float hor = Input.GetAxisRaw("Horizontal");
        float ver = Input.GetAxisRaw("Vertical");

        movement.PassInput(new Vector2(hor, ver));

        ReadMouseInput();
    }

    private void ReadMouseInput()
    {
        float hor = Input.GetAxisRaw("Mouse X");
        float ver = Input.GetAxisRaw("Mouse Y");

        camera.PassInput(new Vector2(hor, ver));
    }
}
