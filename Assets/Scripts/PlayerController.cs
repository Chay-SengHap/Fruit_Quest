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


    [Header("Better Jump")]
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;

    [SerializeField] private int amountOfJump = 1;
    private int remainingJump;

    private PlayerControls playerControls;
    private Vector2 movement;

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
    }

    private void Move()
    {
        // basic movement
        // in order to recieve a new position = current position + (Direction * movementSpeed * TimeChange)
        // rigidbody.MovePosition(rigidbody.position + (movement * moveSpeed * Time.fixedDeltaTime));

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



        if (remainingJump > 0)
        {

            if (!isGrounded)
            {
                playerAnimator.SetTrigger("doubleJump");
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
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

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