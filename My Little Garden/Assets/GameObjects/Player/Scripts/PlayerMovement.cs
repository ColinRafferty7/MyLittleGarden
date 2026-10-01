using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;

    private Vector2 savedMov;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (savedMov != null)
        {
            rb.linearVelocity = new Vector3(savedMov.x * speed, rb.linearVelocity.y, savedMov.y * speed);
        }
    }

    public void PassInput(Vector2 input)
    {
        Vector3 movement = (transform.forward * input.y + transform.right * input.x).normalized;
        savedMov = new Vector2(movement.x, movement.z);
    }
}
