using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{

    public InputActionAsset playerControls;
    public InputAction movement;
    public Rigidbody2D rb;
    public float speed;

    void Start()
    {
        movement.Enable();
        playerControls.Enable();
    }

    void OnDisable()
    {
        movement.Disable();
        playerControls.Disable();
    }

    void Update()
    {
        rb.linearVelocity += speed * movement.ReadValue<Vector2>();
    }
}
