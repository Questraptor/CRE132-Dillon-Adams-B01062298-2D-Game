using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementPlatformer : MonoBehaviour
{
    public InputSystem_Actions actions;

    public float speed;

    [SerializeField] private Animator animator;

    public float jumpForce;

    public Transform groundCheckTransform;

    public float groundCheckRadius;

    public LayerMask groundLayer;

    bool isGrounded;

    float move;

    Rigidbody2D rb;

    public float wallJumpTime = 0.2f;

    public float wallSlideSpeed = 0.3f;

    public float wallDistance = 0.5f;

    bool isWallSliding = false;

    RaycastHit2D WallCheckHit;

    float jumpTime;

    bool isFacingRight = true;

    public LayerMask wallLayer;

    void Awake()
    {
        actions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.Move.performed += Movement;
        actions.Player.Jump.performed += Jumping;

        actions.Player.Move.canceled += Movement;
        actions.Player.Jump.canceled += Jumping;
    }

    void OnDisable()
    {
        actions.Player.Disable();
        actions.Player.Move.performed -= Movement;
        actions.Player.Jump.performed -= Jumping;
    }

    void Movement(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>().x;
    }

    public void Jumping(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (isGrounded || isWallSliding)
            {
                rb.linearVelocityY = jumpForce;

                if (isWallSliding)
                {
                    if (isFacingRight)
                    {
                        move = -1;
                    }
                    else
                    {
                        move = 1;
                    }
                }
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheckTransform.position, groundCheckRadius, groundLayer);

        rb.linearVelocityX = move * speed;


    }
    void FixedUpdate()
    {
        if (rb.linearVelocityX < 0)
        {
            isFacingRight = false;
            animator.SetBool("isFacingRight", false);
        }
        else if (rb.linearVelocityX > 0)
        {
            isFacingRight = true;
            animator.SetBool("isFacingRight", true);
        }

        if (move == 0)
        {
            animator.SetBool("isWalking", false);
        }
        else
        {
            animator.SetBool("isWalking", true);
        }
        
        if (isGrounded == true)
        {
            animator.SetBool("isGrounded", true);
        }
        else
        {
            animator.SetBool("isGrounded", false);
        }

        if (isGrounded == false && rb.linearVelocityY < 0)
        {
            animator.SetBool("isFalling", true);
        }
        else if (isGrounded == false && rb.linearVelocityY > 0)
        {
            animator.SetBool("isFalling", false);
        }
        else if (isGrounded == true)
        {
            animator.SetBool("isFalling", false);
        }

        if (isWallSliding == true)
        {
            animator.SetBool("isWallSliding", true);
        }
        else
        {
            animator.SetBool("isWallSliding", false);
        }

            if (isFacingRight)
            {
                WallCheckHit = Physics2D.Raycast(transform.position, new Vector2(wallDistance, 0), wallDistance, wallLayer);
                //Debug.DrawRay(transform.position, new Vector2(wallDistance, 0), Color.green);
            }
            else
            {
                WallCheckHit = Physics2D.Raycast(transform.position, new Vector2(-wallDistance, 0), wallDistance, wallLayer);
                //Debug.DrawRay(transform.position, new Vector2(-wallDistance, 0), Color.green);
            }

            if (WallCheckHit && !isGrounded && rb.linearVelocityX != 0)
            {
                isWallSliding = true;
                jumpTime = Time.time + wallJumpTime;
            }
            else if (jumpTime < Time.time)
            {
                isWallSliding = false;
            }

            if (isWallSliding)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, wallSlideSpeed, float.MaxValue));
            }

        }
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheckTransform.position, groundCheckRadius);
        }
    }
