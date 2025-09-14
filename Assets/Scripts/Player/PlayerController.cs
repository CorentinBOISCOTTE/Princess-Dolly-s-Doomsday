using System.Collections;
using FMOD.Studio;
using UnityEngine;
using UnityEngine.InputSystem;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class PlayerController : MonoBehaviour
{
    private PlayerCharacter m_player;

    [Header("Input Actions")] [SerializeField]
    private InputActionReference m_moveAction;

    [SerializeField] private InputActionReference m_jumpAction;
    [SerializeField] private InputActionReference m_rotateAction;
    [SerializeField] private InputActionReference m_shootAction;
    [SerializeField] private InputActionReference m_reloadAction;
    [SerializeField] private InputActionReference m_meleeAction;
    [SerializeField] private InputActionReference m_pauseAction;
    [SerializeField] private InputActionReference m_weaponAction1;
    [SerializeField] private InputActionReference m_weaponAction2;
    [SerializeField] private InputActionReference m_weaponAction3;
    [SerializeField] private InputActionReference m_weaponAction4;
    [SerializeField] private InputActionReference m_throwableAction;

    [Header("Movement")] [SerializeField] private float m_jumpForce = 1.5f;
    [SerializeField] private float m_movementSpeed = 5.0f;
    [SerializeField] private float gravityScale = 1.0f;

    [SerializeField] private CharacterController m_controller;
    [SerializeField] private Animator m_animator;

    private readonly string m_shootingParameter = "IsShooting";
    private readonly string m_reloadingParameter = "IsReloading";
    private readonly string m_weaponParameter = "Weapon";

    [Header("Sound Settings")] private EventInstance m_playerFootstepsInstance;

    private bool m_previousGroundedState;

    private readonly float m_gravityValue = -9.81f;

    private bool m_groundedPlayer;
    private Vector3 m_playerVelocity;
    private Vector2 m_moveInput;
    private bool m_canJump;
    private float m_yRotation;
	private bool m_isShooting = false;

    public bool GetIsShooting => m_isShooting;
    
    public Animator GetAnimator => m_animator;
    
    private GameManager mGameManager;

    private GameManager m_gameManager
    {
        get
        {
            if (!mGameManager)
                mGameManager = GameManager.Instance;
            return mGameManager;
        }
    }


    private void Awake()
    {
        m_player = GetComponent<PlayerCharacter>();
    }


    private void Start()
    {
        m_playerFootstepsInstance = AudioManager.Instance.CreateEventInstance(FMODEvents.Instance.playerFootsteps);
        m_previousGroundedState = m_groundedPlayer;
        
        Cursor.lockState =  CursorLockMode.Locked;
        Cursor.visible =  false;
    }


    private void Update()
    {
        Debug.Log(m_animator.GetInteger("Weapon").ToString());
        if (m_gameManager.State == Gamestate.Menus)
            return;

        Rotate();
        Move();
        UpdateSound();

        if (m_isShooting)
            m_player.GetEquippedWeapon?.Shoot();
    }


    private void FixedUpdate()
    {
        CheckGrounded();
        Gravity();
        Jump();
        ApplyDrag();
    }


    private void CheckGrounded()
    {
        float radius = m_controller.radius;
        float height = m_controller.height;
        Vector3 origin = transform.position - new Vector3(0f, height * 0.5f - radius, 0f);
        Vector3 direction = Vector3.down;
        float distance = 0.1f;

        m_groundedPlayer = Physics.SphereCast(origin, radius, direction, out RaycastHit hit, distance);
        if (m_groundedPlayer && !m_previousGroundedState)
            AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.playerLand, transform.position);
        m_previousGroundedState = m_groundedPlayer;
    }

    private void Gravity()
    {
        if (m_groundedPlayer && m_playerVelocity.y < 0f)
        {
            m_playerVelocity.y = -1f;
            return;
        }

        // Apply gravity
        m_playerVelocity.y += m_gravityValue * gravityScale * Time.fixedDeltaTime;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    private void Jump()
    {
        if (!m_canJump)
            return;

        // Jump
        m_playerVelocity.y = Mathf.Sqrt(m_jumpForce * -2.0f * m_gravityValue);
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.playerJump, transform.position);
        m_canJump = false;
    }

    private void ApplyDrag()
    {
        float drag = 5f;
        m_playerVelocity.x /= 1 + drag * Time.fixedDeltaTime;
        m_playerVelocity.z /= 1 + drag * Time.fixedDeltaTime;
    }

    private void Move()
    {
        // Read input
        Vector2 input = m_moveInput.normalized;
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move.y = 0f;
        move = Vector3.ClampMagnitude(move, 1f);

        // Combine horizontal and vertical movement
        Vector3 finalMove = move * m_movementSpeed + m_playerVelocity;
        m_controller.Move(finalMove * Time.deltaTime);
    }

    private void Rotate()
    {
        float rotationAmount = m_yRotation * Time.deltaTime * m_gameManager.ySensitivity;
        transform.Rotate(0f, rotationAmount, 0f, Space.Self);
    }

    public void AddVelocity(Vector3 velocity)
    {
        m_playerVelocity += velocity;
        Debug.Log("Added velocity: " + velocity);
    }

    private void OnEnable()
    {
        m_moveAction.action.Enable();
        m_jumpAction.action.Enable();
        m_rotateAction.action.Enable();
        m_shootAction.action.Enable();
        m_reloadAction.action.Enable();
        m_meleeAction.action.Enable();
        m_pauseAction.action.Enable();
        m_weaponAction1.action.Enable();
        m_weaponAction2.action.Enable();
        m_weaponAction3.action.Enable();
        m_weaponAction4.action.Enable();
        m_throwableAction.action.Enable();

        m_moveAction.action.performed += OnMove;
        m_moveAction.action.canceled += OnMove;

        m_jumpAction.action.performed += OnJump;

        m_rotateAction.action.performed += OnRotate;
        m_rotateAction.action.canceled += OnRotate;

        m_shootAction.action.performed += OnShoot;
        m_shootAction.action.canceled += OnStopShooting;

        m_reloadAction.action.performed += OnReload;

        m_meleeAction.action.performed += OnMelee;

        m_pauseAction.action.performed += OnPause;

        m_weaponAction1.action.performed += OnWeapon1;
        m_weaponAction2.action.performed += OnWeapon2;
        m_weaponAction3.action.performed += OnWeapon3;
        m_weaponAction4.action.performed += OnWeapon4;

        m_throwableAction.action.performed += OnThrowable;
    }

    private void OnDisable()
    {
        m_moveAction.action.Disable();
        m_jumpAction.action.Disable();
        m_rotateAction.action.Disable();
        m_shootAction.action.Disable();
        m_reloadAction.action.Disable();
        m_meleeAction.action.Disable();
        m_pauseAction.action.Disable();
        m_weaponAction1.action.Disable();
        m_weaponAction2.action.Disable();
        m_weaponAction3.action.Disable();
        m_weaponAction4.action.Disable();
        m_throwableAction.action.Disable();

        m_moveAction.action.performed -= OnMove;
        m_moveAction.action.canceled -= OnMove;

        m_jumpAction.action.performed -= OnJump;

        m_rotateAction.action.performed -= OnRotate;
        m_rotateAction.action.canceled -= OnRotate;

        m_shootAction.action.performed -= OnShoot;
        m_shootAction.action.canceled -= OnStopShooting;

        m_reloadAction.action.performed -= OnReload;

        m_meleeAction.action.performed -= OnMelee;

        m_pauseAction.action.performed -= OnPause;

        m_weaponAction1.action.performed -= OnWeapon1;
        m_weaponAction2.action.performed -= OnWeapon2;
        m_weaponAction3.action.performed -= OnWeapon3;
        m_weaponAction4.action.performed -= OnWeapon4;

        m_throwableAction.action.performed -= OnThrowable;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        m_moveInput = context.ReadValue<Vector2>();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (m_groundedPlayer)
            m_canJump = true;
    }

    private void OnRotate(InputAction.CallbackContext context)
    {
        m_yRotation = context.ReadValue<float>();
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        if (!m_player.GetEquippedWeapon)
            return;
        
        m_isShooting = true;
        m_animator.SetBool(m_shootingParameter, true);

        StartCoroutine(ShootRoutine());

        m_player.GetEquippedWeapon?.Shoot();
    }

    private void OnStopShooting(InputAction.CallbackContext context)
    {
        m_isShooting = false;
    }

    private IEnumerator ShootRoutine()
    {
        if (!m_player.GetEquippedWeapon)
            yield break;

        while (m_isShooting && m_player.GetEquippedWeapon.GetCanShoot)
            yield return new WaitForSeconds(m_player.GetEquippedWeapon.GetFireRate);

        m_animator.SetBool(m_shootingParameter, false);
    }

    private void OnReload(InputAction.CallbackContext context)
    {
        if (!m_player.GetEquippedWeapon)
            return;
        
        m_player.GetEquippedWeapon?.Reload();
        if (m_player.GetEquippedWeapon && !m_player.GetEquippedWeapon.canReloadAnimation)
            return;

        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        if (!m_player.GetEquippedWeapon)
            yield break;

        m_player.GetEquippedWeapon.canReloadAnimation = false;
        m_animator.SetBool(m_reloadingParameter, true);

        yield return new WaitForSeconds(m_player.GetEquippedWeapon!.GetReloadTime);
        m_animator.SetBool(m_reloadingParameter, false);
    }

    private void OnMelee(InputAction.CallbackContext context)
    {
        Debug.Log("Melee");
        m_player.Melee();
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            UIManager.Instance.SwitchPanel(UIState.Pause);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            m_gameManager.Pause();
        }
        else
        {
            UIManager.Instance.SwitchPanel(UIState.HUD);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            m_gameManager.Resume();
        }
    }

    private void OnWeapon1(InputAction.CallbackContext context)
    {
        if (!m_player.GetEquippedWeapon)
            return;
        
        if (m_isShooting || m_player.GetEquippedWeapon.GetIsReloading)
            return;
        
        m_player.SwitchWeapon(1);
        EquipWeaponAnimation();
        Debug.Log("Weapon1");
    }

    private void OnWeapon2(InputAction.CallbackContext context)
    {
        if (!m_player.GetEquippedWeapon)
            return;
        
        if (m_isShooting || m_player.GetEquippedWeapon.GetIsReloading)
            return;
        
        m_player.SwitchWeapon(2);
        EquipWeaponAnimation();
        Debug.Log("Weapon2");
    }

    private void OnWeapon3(InputAction.CallbackContext context)
    {
        if (!m_player.GetEquippedWeapon)
            return;

        if (m_isShooting || m_player.GetEquippedWeapon.GetIsReloading)
            return;

        m_player.SwitchWeapon(3);
        EquipWeaponAnimation();
        Debug.Log("Weapon3");
    }

    private void OnWeapon4(InputAction.CallbackContext context)
    {
        if (!m_player.GetEquippedWeapon)
            return;
        
        if (m_isShooting || m_player.GetEquippedWeapon.GetIsReloading)
            return;
        
        m_player.SwitchWeapon(4);
        EquipWeaponAnimation();
        Debug.Log("Weapon4");
    }

    private void OnThrowable(InputAction.CallbackContext context)
    {
        Debug.Log("Throwable");
    }

    public void EquipWeaponAnimation()
    {
        WeaponBase weapon = m_player.GetEquippedWeapon;

        if (!weapon)
            return;

        if (weapon is WeaponRifle)
        {
            m_animator.SetInteger(m_weaponParameter, 0);
            return;
        }

        if (weapon is WeaponShotgun)
        {
            m_animator.SetInteger(m_weaponParameter, 1);
            return;
        }

        if (weapon is WeaponMachinegun)
        {
            m_animator.SetInteger(m_weaponParameter, 2);
            return;
        }

        if (weapon is WeaponRocketLauncher) m_animator.SetInteger(m_weaponParameter, 3);
    }


    private void UpdateSound()
    {
        if (m_controller.velocity.magnitude >= 0.1f && m_groundedPlayer)
        {
            PLAYBACK_STATE playbackState;
            m_playerFootstepsInstance.getPlaybackState(out playbackState);

            if (playbackState.Equals(PLAYBACK_STATE.STOPPED)) m_playerFootstepsInstance.start();
        }
        else
        {
            m_playerFootstepsInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
}