using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class WeaponBase : MonoBehaviour
{
    [Tooltip("The number of bullets shots (per minute)")] [SerializeField] protected float fireRate = 0.1f;
    [Tooltip("The reload time (in seconds)")] [SerializeField] protected float reloadTime = 1.0f;
    [Tooltip("The default damage value for this weapon")] [SerializeField] protected int defaultDamage = 100;
    [Tooltip("The max critical damage multiplier (1 = default)")] [SerializeField] protected float damageMultiplier = 2.0f;
    [Tooltip("The max weapon range")] [SerializeField] protected float maxWeaponRange = 500.0f;
    [Tooltip("The size of the magazine")] [SerializeField] protected int magazineSize = 5;
    [Tooltip("The maximum ammo count a player can have a once for this weapon")] [SerializeField] protected int maxAmmoCount = 130;
    [Tooltip("The default ammo count (when starting the game)")] [SerializeField] protected int defaultAmmoCount = 100;
    [SerializeField] protected InputActionReference shootAction;
    [SerializeField] protected InputActionReference reloadAction;
    protected int currentTotalAmmoCount = 0;
    protected int currentAmmoCountInMagazine = 0;
    
    private bool m_isReloading = false;
    private bool m_canShoot = true;
    private bool m_canReload = true;
    
    protected GameManager mGameManager;
    protected GameManager m_gameManager
    {
        get
        {
            if (mGameManager == null)
                mGameManager = GameManager.Get;
            return mGameManager;
        }
    }

    protected virtual void OnEnable()
    {
        shootAction.action.Enable();
        reloadAction.action.Enable();

        shootAction.action.performed += OnShoot;
        
        reloadAction.action.performed += OnReload;
    }

    protected virtual void OnDisable()
    {
        shootAction.action.Disable();
        reloadAction.action.Disable();

        shootAction.action.performed -= OnShoot;
        
        reloadAction.action.performed -= OnReload;
    }

    private void Awake()
    {
        currentTotalAmmoCount = defaultAmmoCount;
        currentAmmoCountInMagazine = magazineSize;
    }

    public virtual void Shoot()
    {
        if (currentTotalAmmoCount <= 0 || currentAmmoCountInMagazine <= 0)
            m_canShoot = false;
        
        if (!m_canShoot || m_isReloading)
            return;

        m_canShoot = false;
        
        RaycastHit hit = new();
        Ray ray = Camera.main!.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(ray.origin, ray.direction * maxWeaponRange, Color.red, 5.0f);
        Debug.Log("Boom");
        
        --currentAmmoCountInMagazine;

        m_canShoot = true;
    }

    
    public virtual void Reload()
    {
        if (!m_canReload)
            return;
        
        m_isReloading = true;
        m_canReload = false;
        m_canShoot = false;
        
        m_isReloading = false;
        m_canReload = true;
        m_canShoot = true;
    }


    public virtual void Hit()
    {
        /*
         * if (hitTarget == enemy)
         * then deal damage to enemy
         */
    }

    protected virtual void OnShoot(InputAction.CallbackContext context)
    {
        if (!m_gameManager.isPlaying)
            return;
        
        Shoot();
    }

    protected virtual void OnReload(InputAction.CallbackContext context)
    {
        if (!m_gameManager.isPlaying)
            return;
        
        Reload();
    }
}
