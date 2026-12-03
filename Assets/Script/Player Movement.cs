using UnityEngine;
using UnityEngine.InputSystem;

// Horizontal movement plus jumping. Hold up to jump (and keep bouncing while held);
// up also floats you (fall slower / jump higher), down dives (fall faster / jump shorter).
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;

    [Header("Jump")]
    [SerializeField] private float jumpSpeed = 9f;
    [SerializeField] private float baseGravityScale = 2f;
    [Tooltip("Gravity multiplier while holding up (lower = floatier).")]
    [SerializeField] private float holdUpGravity = 0.5f;
    [Tooltip("Gravity multiplier while holding down (higher = faster fall).")]
    [SerializeField] private float holdDownGravity = 2f;

    private InputAction moveAction;
    private Vector2 moveAmt;
    private Rigidbody2D rb;
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        // Enable explicitly: with Domain Reload off, project-wide actions aren't always enabled yet.
        moveAction.Enable();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveAmt = moveAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        float vertical = moveAmt.y;
        float gravityMul = vertical > 0.5f ? holdUpGravity : vertical < -0.5f ? holdDownGravity : 1f;
        rb.gravityScale = baseGravityScale * gravityMul;

        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveAmt.x * moveSpeed;

        // Holding up jumps, and keeps bouncing on each landing while held.
        if (vertical > 0.5f && velocity.y <= 0.01f && IsGrounded())
        {
            velocity.y = jumpSpeed;
        }

        rb.linearVelocity = velocity;
    }

    private bool IsGrounded()
    {
        int count = rb.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            // Normals point away from the other collider, so ground pushes us up.
            if (!contacts[i].collider.isTrigger && !contacts[i].otherCollider.isTrigger && contacts[i].normal.y > 0.5f)
                return true;
        }
        return false;
    }
}
