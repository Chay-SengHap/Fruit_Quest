using System;
using System.Runtime.Serialization;
using NUnit.Framework;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    // [SerializeField] is an attribute that makes a private variable show up and be editable in the Unity Inspector
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;


    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = .2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask platformLayer;


    [Header("Better Jump")]
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;

    [SerializeField] private int amountOfJump = 1;
    private int remainingJump;

    private PlayerControls playerControls;
    private Vector2 movement;

    // is Hit or Not animetion
    [Header("Hit / Knockback")]
    [SerializeField] private float knockbackForceX = 10f;
    [SerializeField] private float knockbackForceY = 9f;
    [SerializeField] private float knockbackDuration = 0.3f;
    [SerializeField] private float invincibleDuration = 0.6f;

    private bool isKnockedBack;
    private bool isInvincible;



    [Header("Audio")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip collectSound;
    private AudioSource audioSource;



    [Header("Wall Jump")]
    [SerializeField] private Transform leftWallCheck;
    [SerializeField] private Transform rightWallCheck;
    [SerializeField] private float wallCheckRadius = 0.2f;
    [SerializeField] private float wallSlideSpeed = 2f;
    [SerializeField] private float wallJumpForceX = 8f;
    [SerializeField] private float wallJumpForceY = 11f;
    [SerializeField] private float wallJumpTime = 0.2f;

    private bool touchingLeftWall;
    private bool touchingRightWall;
    private bool isWallSliding;
    private float wallJumpTimer;



    // rigidbody 2d
    private Rigidbody2D rigidbody;

    private bool isGrounded;

    private Animator playerAnimator;

    private SpriteRenderer spriteRenderer;






    // Awake() is the very first method Unity runs when a GameObject loads—before OnEnable() and before Start().
    private void Awake()
    {
        playerControls = new PlayerControls();
        rigidbody = GetComponent<Rigidbody2D>();
        playerControls.Movement.Jump.performed += onJump;
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerAnimator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();


    }


    // OnEnable() runs every time the object/script is turned on (unlike Awake()/Start(), which only run once).
    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {

        playerControls.Disable();
    }

    //   Update() runs automatically on every single frame while your game is running (usually 60+   
    //   times per second).
    private void Update()
    {
        PlayerInput();
        CheckIsGrounded();
        CheckWall();
        HandleVariableJump();
        UpdateAnimation();
        FlipSprite();
        ResetJump();

    }

    //  good for handling physic
    private void FixedUpdate()
    {
        Move();
        HandleBetterFall();
        if (isWallSliding && rigidbody.linearVelocity.y < -wallSlideSpeed)
        {
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, -wallSlideSpeed);
        }
    }

    private void Move()
    {
        // basic movement
        // in order to recieve a new position = current position + (Direction * movementSpeed * TimeChange)
        // rigidbody.MovePosition(rigidbody.position + (movement * moveSpeed * Time.fixedDeltaTime));

        if (isKnockedBack || wallJumpTimer > 0)
        {
            return;
        }

        rigidbody.linearVelocity = new Vector2(movement.x * moveSpeed, rigidbody.linearVelocity.y);




    }





    //  a callback function , that been call inside the Awake
    private void onJump(InputAction.CallbackContext context)
    {
        // rigidbody.linearVelocity is the speed and direction your Rigidbody2D is currently moving (in Unity units per second).


        // What it does                                                                                

        // When you set:                                                                               

        // rigidbody.linearVelocity = movement * moveSpeed;                                          

        // You are telling Unity's physics engine: "Keep this object moving in this direction at this  
        // speed," and Unity automatically handles collisions and sliding against walls.


        if (isKnockedBack) return;

        // Wall jump first!
        if (isWallSliding)
        {
            if (touchingRightWall)
            {
                rigidbody.linearVelocity = new Vector2(-wallJumpForceX, wallJumpForceY);
            }
            else if (touchingLeftWall)
            {
                rigidbody.linearVelocity = new Vector2(wallJumpForceX, wallJumpForceY);
            }

            wallJumpTimer = wallJumpTime;
            isWallSliding = false;
            remainingJump = amountOfJump;

            if (jumpSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
            return;
        }

        // Normal jump & double jump
        if (remainingJump > 0)
        {
            if (!isGrounded)
            {
                playerAnimator.SetTrigger("doubleJump");
            }

            if (jumpSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }

            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, jumpForce);
            remainingJump -= 1;
        }
    }


    private void ResetJump()
    {
        if (isGrounded)
        {
            remainingJump = amountOfJump;
        }


    }



    private void PlayerInput()
    {
        // in the input action this is where we get the Vector2 value
        movement = playerControls.Movement.Move.ReadValue<Vector2>();
        Debug.Log(movement.x);
        Debug.Log(movement.y);
    }


    private void CheckIsGrounded()
    {

        // Draws an invisible circle at the player's feet (groundCheck.position) with size (groundCheckRadius).                                                                      
        // Returns true if that circle touches any collider on the groundLayer, otherwise false.
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer | platformLayer);

    }


    private void CheckWall()
    {


        if (wallJumpTimer > 0)
        {
            wallJumpTimer -= Time.deltaTime;
        }

        if (leftWallCheck == null || rightWallCheck == null)
        {
            touchingLeftWall = false;
            touchingRightWall = false;
            isWallSliding = false;
            return;
        }

        touchingLeftWall = Physics2D.OverlapCircle(leftWallCheck.position, wallCheckRadius, groundLayer);
        touchingRightWall = Physics2D.OverlapCircle(rightWallCheck.position, wallCheckRadius, groundLayer);

        bool touchingAnyWall = touchingLeftWall || touchingRightWall;
        isWallSliding = !isGrounded && touchingAnyWall && rigidbody.linearVelocity.y < 0;

    }



    private void HandleBetterFall()
    {

        if (rigidbody.linearVelocity.y < 0)
        {
            // Vector2.up is just shorthand for new Vector2(0,  1) (X = 0, Y = 1).
            rigidbody.linearVelocity += Vector2.up * Physics2D.gravity.y * fallMultiplier * Time.fixedDeltaTime;
        }

    }

    private void HandleVariableJump()
    {

        bool releaseJumpEarly = rigidbody.linearVelocity.y > 0 && !playerControls.Movement.Jump.IsPressed();

        if (releaseJumpEarly)
        {
            rigidbody.linearVelocity += Vector2.up * Physics2D.gravity.y * lowJumpMultiplier * Time.deltaTime;
        }


    }


    private void UpdateAnimation()
    {

        playerAnimator.SetFloat("moveX", movement.x);
        playerAnimator.SetBool("isGround", isGrounded);
        playerAnimator.SetFloat("velocityY", rigidbody.linearVelocity.y);
        playerAnimator.SetBool("isWallSliding", isWallSliding);
    }


    private void FlipSprite()
    {

        if (movement.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (movement.x > 0)
        {
            spriteRenderer.flipX = false;
        }

    }

    public void TakeHit(Vector2 trapPosition)
    {
        if (isInvincible) return;
        GameManagement.GameManager.Instance?.TakeDamage();
        StartCoroutine(KnockbackRoutine(trapPosition));
    }

    public void PlayCollectSound()
    {
        if (collectSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(collectSound);
        }
    }

    private System.Collections.IEnumerator KnockbackRoutine(Vector2 trapPosition)
    {
        isKnockedBack = true;
        isInvincible = true;


        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        // Push away from the trap (if dead-center above it, push opposite to facing direction)
        float diffX = transform.position.x - trapPosition.x;
        float dirX = Mathf.Abs(diffX) < 0.05f
            ? (spriteRenderer.flipX ? 1f : -1f)
            : Mathf.Sign(diffX);

        // Setting linearVelocity directly ensures consistent push even while falling fast
        rigidbody.linearVelocity = new Vector2(dirX * knockbackForceX, knockbackForceY);
        playerAnimator.SetTrigger("hit");

        yield return new WaitForSeconds(knockbackDuration);
        isKnockedBack = false;

        // Remaining invincibility time so staying near spikes doesn't spam-hit you
        float remaining = Mathf.Max(0f, invincibleDuration - knockbackDuration);
        if (remaining > 0f)
        {
            yield return new WaitForSeconds(remaining);
        }

        isInvincible = false;
    }





}


// Awake , OnEnable , OnDisable

// Think of your script like a TV:                                                             

//   • Awake() = Buying the TV and plugging it in (happens once).                                
//   • OnEnable() = Pressing the Power ON button (turn on controls/listeners).                   
//   • OnDisable() = Pressing the Power OFF button (turn off controls/listeners so it doesn't    
//   waste power or react while turned off).                                                     

//   So whenever your player is hidden/paused/dead, OnDisable() turns off playerControls so      
//   button presses don't do anything. When the player comes back, OnEnable() turns              
//   playerControls back on.