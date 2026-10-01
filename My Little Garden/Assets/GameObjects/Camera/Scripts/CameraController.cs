using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float sensitivity;

    private Vector3 offset = new Vector3(0f, 0.4f, 0f);

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void PassInput(Vector2 input)
    {
        //transform.RotateAround(target.position, Vector3.up, input.x * sensitivity);
        target.RotateAround(target.position, Vector3.up, input.x * sensitivity);

        transform.RotateAround(target.position + offset, target.right, -input.y * sensitivity);
    }
}
