using System;
using System.Collections;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;


public class WeaponBase : MonoBehaviour
{
    [Tooltip("The number of bullets shots (per minute)")] [SerializeField] protected float fireRate = 0.1f;
    [Tooltip("The max reload time (in seconds)")] [SerializeField] protected float maxReloadTime = 3.0f;
    [Tooltip("The default damage value for this weapon")] [SerializeField] protected int defaultDamage = 100;
    [Tooltip("The max critical damage multiplier (1 = default)")] [SerializeField] protected float damageMultiplier = 2.0f;
    [Tooltip("The max weapon range")] [SerializeField] protected float maxWeaponRange = 500.0f;
    [Tooltip("The size of the magazine")] [SerializeField] protected int magazineSize = 5;
    [Tooltip("The maximum ammo count a player can have a once for this weapon")] [SerializeField] protected int maxAmmoCount = 130;
    [Tooltip("The default ammo count (when starting the game)")] [SerializeField] protected int defaultAmmoCount = 100;
    protected int currentTotalAmmoCount = 0;
    protected int currentAmmoCountInMagazine = 0;
    
    private bool m_isReloading = false;
    private bool m_canShoot = true;
    private bool m_canReload = true;

    protected float reloadTimer = 0.0f;
    
    private Coroutine m_currentReloadCoroutine = null;
    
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
        if (!m_canReload || currentAmmoCountInMagazine >= magazineSize ||currentTotalAmmoCount <= 0)
            return;

        if (m_isReloading && m_currentReloadCoroutine != null)
        {
            StopCoroutine(m_currentReloadCoroutine);
            m_isReloading = false;
            m_canReload = true;
        }

        m_currentReloadCoroutine = StartCoroutine(ReloadProcess());
    }


    IEnumerator ReloadProcess()
    {
        m_isReloading = true;
        m_canReload = false;
        m_canShoot = false;
        
        float bulletsToLoad = magazineSize - currentAmmoCountInMagazine;
        if (bulletsToLoad <= 0)
            yield break;
        
        float timePerBullet = maxReloadTime / magazineSize;

        for (int bulletAdded = 0; bulletAdded < bulletsToLoad; ++bulletAdded)
        {
            yield return new WaitForSeconds(timePerBullet);
            ++currentAmmoCountInMagazine;
            --currentTotalAmmoCount;

            if (bulletAdded == 0)
                m_canShoot = true;
        }
        
        m_isReloading = false;
        m_canReload = true;
    }


    public virtual void Hit()
    {
        /*
         * if (hitTarget == enemy)
         * then deal damage to enemy
         */
    }
}
