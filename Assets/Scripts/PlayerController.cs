using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }
    //task1
    public float moveSpeed = 3f;
    private Rigidbody2D body;
    //task2
    private FacingDirection facingDirection = FacingDirection.left;

    public float apexHeight = 3f;
    public float apexTime = 0.5f;
    public float terminalSpeed = 20f;
    public float coyoteTime = 0.1f;

    public Vector2 groundCheckOffset = new Vector2(0f, -0.65f);
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
    public LayerMask groundCheckMask;

    private float gravity;
    private float jumpVelocity;
    private float coyoteTimer;
    private bool isGrounded = false;
    private bool isJumping = false;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();

        body.gravityScale = 0f;
        gravity = -2f * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2f* apexHeight/apexTime;
    }

    void Update()
    {
        
        Vector2 playerInput = new Vector2();

        checkForGround();

        if (isGrounded)
        {
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }
        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.



        if (Keyboard.current != null)
        {
            if(Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                playerInput.x -= 1f;
            }

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                playerInput.x += 1f;
            }

        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping && (isGrounded || coyoteTimer > 0f))
        {
            isJumping = true;
            coyoteTimer = 0f;
            isGrounded = false;
        }

        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        float horizontalSpeed = playerInput.x * moveSpeed;
        body.linearVelocity = new Vector2(horizontalSpeed, body.linearVelocity.y);
    }

    private void FixedUpdate()
    {
        float verticalSpeed = body.linearVelocity.y;

        verticalSpeed += gravity * Time.fixedDeltaTime;
        if(verticalSpeed < -terminalSpeed)
        {
            verticalSpeed = -terminalSpeed;
        }

        if (isJumping)
        {
            verticalSpeed = jumpVelocity;
            isJumping= false;
        }
        body.linearVelocity = new Vector2(body.linearVelocity.x, verticalSpeed);

    }

    private void checkForGround()
    {
        isGrounded = Physics2D.OverlapBox(transform.position + (Vector3)groundCheckOffset, groundCheckSize, 0f, groundCheckMask);
        if(isJumping || body.linearVelocity.y > 0.01f)
        {
            isGrounded = false;
        }
    }



    public bool IsWalking()
    {
        if(body.linearVelocity.x < -0.01f || body.linearVelocity.x >0.01f)
        {
            return true;
        }
        return false;
    }
    public bool IsGrounded()
    {
        return isGrounded;
    }


    public FacingDirection GetFacingDirection()
    {
        if(body.linearVelocity.x < -0.01f)
        {
            facingDirection = FacingDirection.left;
        }
        else if(body.linearVelocity.x > 0.01f)
        {
            facingDirection = FacingDirection.right;
        }
        return facingDirection;
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position+(Vector3)groundCheckOffset, groundCheckSize);
    }
}
