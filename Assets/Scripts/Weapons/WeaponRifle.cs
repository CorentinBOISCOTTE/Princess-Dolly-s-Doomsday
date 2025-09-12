using FMOD.Studio;
using UnityEngine;

public class WeaponRifle : WeaponBase
{
    public WeaponRifle() { }
    
    [Header("Sound Settings")] private EventInstance m_shootingInstance;
    
    private PlayerController m_playerController;

    protected WeaponRifle(WeaponRifle other) : base(other)
    {
        
    }

    private void Start()
    {
        m_playerController = FindObjectOfType<PlayerController>();
        m_shootingInstance = AudioManager.instance.CreateEventInstance(FMODEvents.instance.riffleShoot);
    }
    
    private void Update()
    {
        if (CurrentAmmoCountInMagazine < magazineSize)
        {
            CanReload = true;
            canReloadAnimation = true;
        }
        
        UpdateSound();
    }
    
    public override void Shoot()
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

    
    public override void Reload()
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
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.riffleReload, transform.position);
    }
    
    private void UpdateSound()
    {
        if (m_playerController.GetIsShooting)
        {
            PLAYBACK_STATE playbackState;
            m_shootingInstance.getPlaybackState(out playbackState);

            if (playbackState.Equals(PLAYBACK_STATE.STOPPED)) m_shootingInstance.start();
        }
        else
        {
            m_shootingInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
}