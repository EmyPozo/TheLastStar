
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float jumpForce = 14f;
    public float longJumpMultiplier = 1.6f;
    public float crouchSpeedMultiplier = 0.5f;

    [Header("Deteccion de suelo")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isGrounded;
    private bool isCrouching;
    private bool longJumpReady;
    private float moveInput;
    private bool isRunning;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // Shift = correr
        isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        bool crouchInput = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        if (isGrounded)
        {
            if (crouchInput && !isCrouching)
            {
                isCrouching = true;
                longJumpReady = true;
            }
            if (!crouchInput)
            {
                isCrouching = false;
                longJumpReady = false;
            }
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            if (longJumpReady)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x * 1.3f, jumpForce * longJumpMultiplier);
                longJumpReady = false;
            }
            else
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }

        // Flip sprite
        if (sr != null)
        {
            if (moveInput > 0) sr.flipX = false;
            else if (moveInput < 0) sr.flipX = true;
        }
    }

    void FixedUpdate()
    {
        float speed;
        if (isCrouching)
            speed = walkSpeed * crouchSpeedMultiplier;
        else if (isRunning)
            speed = runSpeed;
        else
            speed = walkSpeed;

        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    // Propiedad publica para que PlayerAnimator lea el estado
    public bool IsRunning => isRunning;
    public bool IsGrounded => isGrounded;

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
