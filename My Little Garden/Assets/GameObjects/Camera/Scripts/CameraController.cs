using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float sensitivity;

    private Vector3 offset = new Vector3(0f, 0.25f, 0f);

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void PassInput(Vector2 input)
    {
        //transform.RotateAround(target.position, Vector3.up, input.x * sensitivity);
        transform.RotateAround(target.position, Vector3.up, input.x * sensitivity);

        target.RotateAround(target.position, target.right, -input.y * sensitivity);
    }

    public IInteractive GetInteraction()
    {
        if (Physics.Raycast(target.position + offset, target.forward, out RaycastHit hit, 2f))
        {
            if (hit.collider.gameObject.TryGetComponent<IInteractive>(out var interactive))
            {
                return interactive;
            }
        }

        return null;
    }
}
