using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    public InputActionReference moveAction;
    public InputActionReference jumpAction;

    private readonly float gravityValue = -9.81f;
    private readonly float jumpHeight = 1.5f;

    private readonly float playerSpeed = 5.0f;

    private CharacterController controller;
    private bool groundedPlayer;
    private Vector3 playerVelocity;

    private void Awake()
    {
        controller = gameObject.AddComponent<CharacterController>();
    }

    private void Update()
    {
        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0)
            playerVelocity.y = 0f;

        // Read input
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 move = new(input.x, 0, input.y);
        move = Vector3.ClampMagnitude(move, 1f);

        if (move != Vector3.zero)
            transform.forward = move;

        // Jump
        if (jumpAction.action.triggered && groundedPlayer)
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2.0f * gravityValue);

        // Apply gravity
        playerVelocity.y += gravityValue * Time.deltaTime;

        // Combine horizontal and vertical movement
        Vector3 finalMove = move * playerSpeed + playerVelocity.y * Vector3.up;
        controller.Move(finalMove * Time.deltaTime);
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }
}