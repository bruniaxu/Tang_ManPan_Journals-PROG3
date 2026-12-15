using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    //animation states from week 13
    public enum CharacterState
    {
        idle, walking, jumping, falling, dead
    }

    //tell the visuals when the state changes
    public Action OnStateChanged;

    //store the current animation state
    public CharacterState CurrentState { get; private set; }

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

    //final assignment
    //the dashing speed
    public float dashSpeed = 12f;
    //dash duration
    public float dashDuration = 0.2f;
    //cooldown for dash
    public float dashCooldown = 0.6f;
    //stores dash
    private bool isDashing = false;
    //stores time
    private float dashTimer;
    //stores cooldown
    private float dashCooldownTimer;
    //stores direction 
    private float dashDirection;

    private float gravity;
    private float jumpVelocity;
    private float coyoteTimer;
    private bool isGrounded = false;
    private bool isJumping = false;
    //stores jumps
    private bool canDoubleJump = false;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();

        body.gravityScale = 0f;
        gravity = -2f * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2f* apexHeight/apexTime;
        //start in the idle state
        ChangeState(CharacterState.idle); 
    }

    void Update()
    {
        
        Vector2 playerInput = new Vector2();

        checkForGround();

        //this part is changed from previous code for double jump mechanic
        if (isGrounded)
        {
            coyoteTimer = coyoteTime;
            canDoubleJump = true; //reset the jumps when the player is on ground
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        //reduce the cooldown timer
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        //reduce the dashing timer while the player is dashing
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
        }

        //movement of the character
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                playerInput.x -= 1f;
            }

            if (Keyboard.current.dKey.isPressed ||Keyboard.current.rightArrowKey.isPressed)
            {
                playerInput.x += 1f;
            }

            //replaced to allow extra jumping for the player in air
            if (Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping && (isGrounded || coyoteTimer > 0f || canDoubleJump))
            {
                //only allow extra jump when coyotetime or ground is unavailable
                if (!isGrounded && coyoteTimer <= 0f)
                {
                    canDoubleJump = false;
                }

                isJumping = true;
                coyoteTimer = 0f;
                isGrounded = false;

                //stop the dashing before jumping
                if (isDashing)
                {
                    isDashing = false;
                    dashCooldownTimer = dashCooldown; //starts cooldown when a jump stops the dash
                }
            }

            //dash activate when its not on cooldown and isgrounded
            if (Keyboard.current.leftShiftKey.wasPressedThisFrame && isGrounded && !isDashing && dashCooldownTimer <= 0f)
            {
                isDashing = true; //dash as active
                dashTimer = dashDuration; 

                if (playerInput.x < 0f)
                {
                    dashDirection = -1f; //dash left when left is pressed
                }
                else if (playerInput.x > 0f)
                {
                    dashDirection = 1f; //dash right when right is pressed
                }
                else if (GetFacingDirection() == FacingDirection.left)
                {
                    dashDirection = -1f; //when character is not moving, use the left facing direction
                }
                else
                {
                    dashDirection = 1f; //use the right facing direction
                }
            }
        }

        MovementUpdate(playerInput);
        MovementUpdate(playerInput);
        UpdateCharacterState(); //choose the animation after checking movement
    }

    //new function for animation
    private void UpdateCharacterState()
    {
        if (CurrentState == CharacterState.dead)
        {
            return;
        }

        if (isJumping)
        {
            ChangeState(CharacterState.jumping); //show jumping
        }
        else if (isDashing)
        {
            ChangeState(CharacterState.walking); //use walking during a dash
        }
        else if (isGrounded)
        {
            if (IsWalking())
            {
                ChangeState(CharacterState.walking);
            }
            else
            {
                ChangeState(CharacterState.idle);
            }
        }
        else if (body.linearVelocity.y > 0f)
        {
            ChangeState(CharacterState.jumping); //show jumping while moving up
        }
        else
        {
            ChangeState(CharacterState.falling); //show falling while moving down
        }
    }

    //notify the visuals only when the state changes
    private void ChangeState(CharacterState state)
    {
        if (CurrentState == state) return;

        CurrentState = state;
        OnStateChanged?.Invoke();
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        float horizontalSpeed = playerInput.x * moveSpeed;
        //check whether dash movement should replace normal movement
        if (isDashing)
        {
            //keep dashing across gaps and stop when the timer runs out
            if (dashTimer <= 0f)
            {
                isDashing = false; //end dash
                dashCooldownTimer = dashCooldown; //start cooldown
            }
            else
            {
                //apply dash speed in the direction saved
                horizontalSpeed = dashDirection * dashSpeed;
            }
        }

        body.linearVelocity = new Vector2(horizontalSpeed, body.linearVelocity.y);
    }

    private void FixedUpdate()
    {
        float verticalSpeed = body.linearVelocity.y;

        //stop vertical movement while dashing across a gap
        if (isDashing)
        {
            verticalSpeed = 0f;
        }
        else
        {
            verticalSpeed += gravity * Time.fixedDeltaTime;
            if (verticalSpeed < -terminalSpeed)
            {
                verticalSpeed = -terminalSpeed;
            }
        }

        if (isJumping)
        {
            verticalSpeed = jumpVelocity;
            isJumping = false;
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

    //new bounce function
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //look for bouncing block
        BouncingBlock bouncingBlock = collision.gameObject.GetComponent<BouncingBlock>();

        //ignore other objects contact when player is bouncing upwards
        if (bouncingBlock == null || body.linearVelocity.y > 0.01f)
        {
            return;
        }

        //check for colliders
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                //stop an active dash so it cannot interrupt the bouncing
                if (isDashing)
                {
                    isDashing = false;
                    dashCooldownTimer = dashCooldown;
                }

                isJumping = false; 
                isGrounded = false;
                coyoteTimer = 0f;
                //allow double jumping
                canDoubleJump = true; 

                //applying bouncing upward speed
                body.linearVelocity = new Vector2(body.linearVelocity.x, bouncingBlock.bounceSpeed);
                break; //only once
            }
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position+(Vector3)groundCheckOffset, groundCheckSize);
    }
}
