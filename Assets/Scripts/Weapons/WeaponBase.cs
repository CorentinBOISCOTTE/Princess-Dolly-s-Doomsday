using System.Collections;
using UnityEngine;


public class WeaponBase : MonoBehaviour
{
    [Tooltip("The number of bullets shots (per minute)")] [SerializeField] 
    protected float fireRate = 0.1f;
    
    [Tooltip("The max reload time (in seconds)")] [SerializeField]
    protected float maxReloadTime = 3.0f;
    
    [Tooltip("The default damage value for this weapon")] [SerializeField]
    protected int defaultDamage = 100;
    
    [Tooltip("The max critical damage multiplier (1 = default)")] [SerializeField]
    protected float damageMultiplier = 2.0f;
    
    [Tooltip("The max weapon range")] [SerializeField] 
    protected float maxWeaponRange = 500.0f;
    
    [Tooltip("The size of the magazine")] [SerializeField]
    protected int magazineSize = 5;
    
    [Tooltip("The maximum ammo count a player can have at once for this weapon")] [SerializeField]
    protected int maxAmmoCount = 130;
    
    [Tooltip("The default ammo count (when starting the game)")] [SerializeField]
    protected int defaultAmmoCount = 100;

    [SerializeField] private LineRenderer lineRenderer;
    private LayerMask m_hitLayers;
    private string[] m_layerNames = new string[3];
    private Camera m_camera;
    
    public int CurrentTotalAmmoCount
    {
        get => m_currentTotalAmmoCount;
        protected set => m_currentTotalAmmoCount = Mathf.Clamp(value, 0, maxAmmoCount);
    }

    public int CurrentAmmoCountInMagazine
    {
        get => m_currentAmmoCountInMagazine;
        protected set => m_currentAmmoCountInMagazine = Mathf.Clamp(value, 0, magazineSize);
    }
    
    private int m_currentTotalAmmoCount = 0; // The total amount count available (does not include the currentAmmoCountInMagazine)
    private int m_currentAmmoCountInMagazine = 0;

    private bool m_isReloading = false;
    private bool m_canShoot = true;
    private bool m_canReload = true;

    private float m_lastShootTime = 0.0f;
    
    private Coroutine m_currentReloadCoroutine = null;


    private void Awake()
    {
        CurrentTotalAmmoCount = defaultAmmoCount;
        CurrentAmmoCountInMagazine = magazineSize;
        m_hitLayers = LayerMask.GetMask("HeadCollider", "BodyCollider", "Object");
        m_camera = Camera.main;
    }
    

    public virtual void Shoot()
    {
        if (CurrentTotalAmmoCount <= 0 || CurrentAmmoCountInMagazine <= 0)
            m_canShoot = false;
        
        if (!m_canShoot || m_isReloading)
            return;

        if (Time.time - m_lastShootTime < fireRate)
            return;

        m_lastShootTime = Time.time;

        Ray ray = m_camera.ScreenPointToRay(Input.mousePosition);
        // TODO: Remove debug lines & cleanup
        Debug.DrawRay(ray.origin, ray.direction * maxWeaponRange, Color.red, 5.0f);

        if (lineRenderer)
        {
            lineRenderer.enabled = true;
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, ray.origin);
            
            if (Physics.Raycast(ray, out RaycastHit hit, maxWeaponRange, m_hitLayers))
            {
                lineRenderer.SetPosition(1, hit.point);
                HandleHit(hit, defaultDamage);
            }
            else 
                lineRenderer.SetPosition(1, ray.direction * maxWeaponRange);
        }
        
        --CurrentAmmoCountInMagazine;

        m_canShoot = true;
    }

    
    public virtual void Reload()
    {
        if (!m_canReload || CurrentAmmoCountInMagazine >= magazineSize ||CurrentTotalAmmoCount <= 0)
            return;

        if (m_isReloading && m_currentReloadCoroutine != null)
        {
            StopCoroutine(m_currentReloadCoroutine);
            m_isReloading = false;
            m_canReload = true;
        }

        m_currentReloadCoroutine = StartCoroutine(ReloadProcess());
    }

    public virtual WeaponBase Copy()
    {
        return gameObject.AddComponent<WeaponBase>();
    }

    protected virtual void HandleHit(RaycastHit hitTarget, int damage)
    {
        if (hitTarget.transform.gameObject.layer == LayerMask.NameToLayer("HeadCollider"))
        {
            hitTarget.collider.gameObject.transform.parent.GetComponent<EnemyBase>().ReceiveDamages(damage);
            Debug.Log("Headshot!");
        }
        else if (hitTarget.transform.gameObject.layer == LayerMask.NameToLayer("BodyCollider"))
        {
            hitTarget.collider.gameObject.transform.parent.GetComponent<EnemyBase>().ReceiveDamages(damage);
            Debug.Log("Bodyshot!");
        }
        else
        {
            Debug.Log("Hit an object : " + hitTarget.transform.gameObject.name);
        }
    }


    private IEnumerator ReloadProcess()
    {
        m_isReloading = true;
        m_canReload = false;
        m_canShoot = false;
        
        float bulletsToLoad = magazineSize - CurrentAmmoCountInMagazine;
        if (bulletsToLoad <= 0)
            yield break;
        
        float timePerBullet = maxReloadTime / magazineSize;

        for (int bulletAdded = 0; bulletAdded < bulletsToLoad; ++bulletAdded)
        {
            yield return new WaitForSeconds(timePerBullet);
            ++CurrentAmmoCountInMagazine;
            --CurrentTotalAmmoCount;

            if (bulletAdded == 0)
                m_canShoot = true;
        }
        
        m_isReloading = false;
        m_canReload = true;
    }
}
