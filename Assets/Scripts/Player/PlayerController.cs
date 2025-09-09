using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference rotateAction;
    [SerializeField] private InputActionReference shootAction;
    [SerializeField] private InputActionReference reloadAction;
    [SerializeField] private InputActionReference meleeAction;
    [SerializeField] private InputActionReference pauseAction;
    
    [Header("Movement")]
    [SerializeField] private float jumpForce = 1.5f;
    [SerializeField] private float movementSpeed = 5.0f;
    
    [SerializeField] private CharacterController controller;

    private readonly float gravityValue = -9.81f;

    private bool groundedPlayer;
    private Vector3 playerVelocity;
    private Vector2 moveInput;
    private bool canJump = false;
    private float yRotation = 0f;
    
    private GameManager mGameManager;

    private GameManager gameManager
    {
        get
        {
            if (mGameManager == null)
                mGameManager = GameManager.Get;
            return mGameManager;
        }
    }


    private void Update()
    {
        Gravity();
        Jump();
        Move();
        Rotate();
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
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move.y = 0f;
        move = Vector3.ClampMagnitude(move, 1f);
        
        // Combine horizontal and vertical movement
        Vector3 finalMove = move * movementSpeed + playerVelocity.y * Vector3.up;
        controller.Move(finalMove * Time.deltaTime);
    }
    
    private void Rotate()
    {
        float rotationAmount = yRotation * Time.deltaTime * gameManager.ySensitivity;
        transform.Rotate(0f, rotationAmount, 0f, Space.Self);
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
        rotateAction.action.Enable();
        shootAction.action.Enable();
        reloadAction.action.Enable();
        meleeAction.action.Enable();
        pauseAction.action.Enable();

        moveAction.action.performed += OnMove;
        moveAction.action.canceled += OnMove;
        
        jumpAction.action.performed += OnJump;
        
        rotateAction.action.performed += OnRotate;
        rotateAction.action.canceled += OnRotate;

        shootAction.action.performed += OnShoot;
        shootAction.action.canceled += OnStopShooting;
        
        reloadAction.action.performed += OnReload;
        
        meleeAction.action.performed += OnMelee;
        
        pauseAction.action.performed += OnPause;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
        rotateAction.action.Disable();
        shootAction.action.Disable();
        reloadAction.action.Disable();
        meleeAction.action.Disable();
        pauseAction.action.Disable();
        
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= OnMove;
        
        jumpAction.action.performed -= OnJump;
        
        rotateAction.action.performed -= OnRotate;
        rotateAction.action.canceled -= OnRotate;

        shootAction.action.performed -= OnShoot;
        shootAction.action.canceled -= OnStopShooting;
        
        reloadAction.action.performed -= OnReload;
        
        meleeAction.action.performed -= OnMelee;
        
        pauseAction.action.performed -= OnPause;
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
    
    private void OnRotate(InputAction.CallbackContext context)
    {
        yRotation =  context.ReadValue<float>();
    }
    
    private void OnShoot(InputAction.CallbackContext context)
    {
        
    }

    private void OnStopShooting(InputAction.CallbackContext context)
    {
        
    }

    private void OnReload(InputAction.CallbackContext context)
    {
        
    }

    private void OnMelee(InputAction.CallbackContext context)
    {
        
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}