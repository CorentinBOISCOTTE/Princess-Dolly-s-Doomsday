using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    
    [Header("Movement")]
    [SerializeField] private float jumpForce = 1.5f;
    [SerializeField] private float movementSpeed = 5.0f;
    
    [SerializeField] private CharacterController controller;

    private readonly float gravityValue = -9.81f;

    private bool groundedPlayer;
    private Vector3 playerVelocity;
    private Vector2 moveInput;
    private bool canJump = false;

    private void Update()
    {
        Gravity();
        Jump();
        Move();
        
        Debug.Log(playerVelocity);
    }

    private void Gravity()
    {
        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0f)
        {
            playerVelocity.y = -1f;
            return;
        }
        
        // Apply gravity
        playerVelocity.y += gravityValue * Time.deltaTime;
        
    }

    private void Jump()
    {
        if (!canJump)
            return;
        
        // Jump
        playerVelocity.y = Mathf.Sqrt(jumpForce * -2.0f * gravityValue);
        canJump = false;
    }

    private void Move()
    {
        // Read input
        Vector2 input = moveInput.normalized;
        Vector3 move = new(input.x, 0, input.y);
        move = Vector3.ClampMagnitude(move, 1f);
        
        // Combine horizontal and vertical movement
        Vector3 finalMove = move * movementSpeed + playerVelocity.y * Vector3.up;
        controller.Move(finalMove * Time.deltaTime);
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();

        moveAction.action.performed += OnMove;
        moveAction.action.canceled += OnMove;
        
        jumpAction.action.performed += OnJump;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
        
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= OnMove;
        
        jumpAction.action.performed -= OnJump;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    
    private void OnJump(InputAction.CallbackContext context)
    {
        if (groundedPlayer)
            canJump = true;
    }
}