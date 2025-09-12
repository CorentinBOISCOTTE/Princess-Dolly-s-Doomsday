using System.Collections;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;


public abstract class WeaponBase : MonoBehaviour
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
    
    [SerializeField] protected GameObject lineRendererPrefab;
    
    protected bool IsReloading = false;
    protected bool CanShoot = true;
    protected bool CanReload = true;
    protected Coroutine CurrentReloadCoroutine = null;
    protected Camera Cam;

    public bool canReloadAnimation = false;
    
    protected LayerMask m_hitLayers;
    private string[] m_layerNames = new string[3];
    
    protected WeaponBase() { }
    protected WeaponBase(WeaponBase other) { }
    
    public int CurrentTotalAmmoCount
    {
        get => m_currentTotalAmmoCount;
        protected set => m_currentTotalAmmoCount = Mathf.Clamp(value, 0, maxAmmoCount);
    }

    public void SetCurrentTotalAmmoCount(int newCount)
    {
        CurrentTotalAmmoCount += newCount;
    }
    
    public int TotalAmmoCount
    {
        get => maxAmmoCount;
    }


    public int CurrentAmmoCountInMagazine
    {
        get => m_currentAmmoCountInMagazine;
        protected set => m_currentAmmoCountInMagazine = Mathf.Clamp(value, 0, magazineSize);
    }
    
    public int CurrentMagazineSize
    {
        get => magazineSize;
    }

    public bool GetCanReload => CanReload;

    public bool GetCanShoot => CanShoot;
    
    public float GetFireRate => fireRate;
    
    public bool GetIsReloading => IsReloading;

    private int m_currentTotalAmmoCount = 0; // The total amount count available (does not include the currentAmmoCountInMagazine)
    private int m_currentAmmoCountInMagazine = 0;
    protected float m_lastShootTime = 0.0f;


    private void Awake()
    {
        CurrentTotalAmmoCount = defaultAmmoCount;
        CurrentAmmoCountInMagazine = magazineSize;
        m_hitLayers = LayerMask.GetMask("HeadCollider", "BodyCollider", "Object");
        Cam = Camera.main;
    }

    private void Update()
    {
        if (CurrentAmmoCountInMagazine < magazineSize)
        {
            CanReload = true;
            canReloadAnimation = true;
        }
    }
    

    public virtual void Shoot()
    {
        if (CurrentTotalAmmoCount <= 0 || CurrentAmmoCountInMagazine <= 0)
            CanShoot = false;
        
        if (!CanShoot)
            return;

        if (Time.time - m_lastShootTime < fireRate)
            return;

        if (IsReloading && CurrentReloadCoroutine != null)
        {
            StopCoroutine(CurrentReloadCoroutine);
            IsReloading = false;
            CanReload = true;
        }
        
        m_lastShootTime = Time.time;
        
        Ray ray = Cam.ScreenPointToRay(Input.mousePosition);
        Vector3 startPoint = ray.origin;
        Vector3 endPoint = startPoint + ray.direction * maxWeaponRange;
        
        if (Physics.Raycast(ray, out RaycastHit hit, maxWeaponRange, m_hitLayers))
        {
            endPoint = hit.point;
            HandleHit(hit, defaultDamage);
        }
        
        GameObject lineRdr = Instantiate(lineRendererPrefab);
        LineRenderer line = lineRdr.GetComponent<LineRenderer>();

        if (lineRdr)
        {
            line.positionCount = 2;
            line.SetPosition(0, startPoint);
            line.SetPosition(1, endPoint);
            line.startWidth = 0.1f;
            line.endWidth = 0.1f;
        }
        
        Destroy(lineRdr, 0.2f);
        
        --CurrentAmmoCountInMagazine;
        CanShoot = true;
    }

    
    public virtual void Reload()
    {
        if (CurrentAmmoCountInMagazine >= magazineSize || CurrentTotalAmmoCount <= 0)
        {
            CanReload = false;
            canReloadAnimation = false;
            return;
        }

        if (IsReloading && CurrentReloadCoroutine != null)
        {
            StopCoroutine(CurrentReloadCoroutine);
            IsReloading = false;
            CanReload = true;
            canReloadAnimation = true;
        }

        CurrentReloadCoroutine = StartCoroutine(ReloadProcess());
    }

    public float GetReloadTime => maxReloadTime;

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


    protected IEnumerator ReloadProcess()
    {
        IsReloading = true;
        CanReload = false;
        CanShoot = false;
        
        int bulletsToLoad = magazineSize - CurrentAmmoCountInMagazine;
        yield return new WaitForSeconds(maxReloadTime);
        
        CurrentAmmoCountInMagazine += bulletsToLoad;
        m_currentTotalAmmoCount -= bulletsToLoad;
        
        IsReloading = false;
        CanReload = true;
        CanShoot = true;
    }
}