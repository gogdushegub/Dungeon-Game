using UnityEngine;
using UnityEngine.InputSystem;

// First-person movement with the Input System: walk, run and jump.
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private float jumpForce = 5f;

    private Rigidbody rb;
    private Collider col;
    private Vector2 moveInput;
    private bool isRunning;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    // Called by Player Input (Invoke Unity Events)
    public void OnMove(InputAction.CallbackContext context) => moveInput = context.ReadValue<Vector2>();
    public void OnRun(InputAction.CallbackContext context) => isRunning = context.ReadValueAsButton();

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded())
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); // instant upward push
    }

    // Ray from the body's centre to just below the feet; true if it hits the floor
    private bool IsGrounded() =>
        Physics.Raycast(col.bounds.center, Vector3.down, col.bounds.extents.y + 0.2f);

    void Update()
    {
        float speed = isRunning ? runSpeed : walkSpeed;
        transform.Translate(new Vector3(moveInput.x, 0f, moveInput.y) * speed * Time.deltaTime);
    }
}