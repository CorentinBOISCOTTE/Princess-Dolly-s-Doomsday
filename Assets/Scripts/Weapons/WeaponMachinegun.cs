using FMOD.Studio;
using UnityEngine;

public class WeaponMachinegun : WeaponBase
{
    [SerializeField] private float m_recoilForce = 1.0f;
    
    private PlayerController m_playerController;
    
    [Header("Sound Settings")] private EventInstance m_shootingInstance;

    private void Start()
    {
        m_playerController = FindFirstObjectByType<PlayerController>();
        m_shootingInstance = AudioManager.Instance.CreateEventInstance(FMODEvents.Instance.machineGunShoot);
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

        if (Physics.Raycast(ray, out RaycastHit hit, maxWeaponRange, m_hitLayers))
            HandleHit(hit, defaultDamage);
            
        --CurrentAmmoCountInMagazine;
        CanShoot = true;
        
        Vector3 force = -Cam.transform.forward.normalized * m_recoilForce;
        m_playerController.AddVelocity(force);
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
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.machineGunReload, transform.position);
    }
    
    private void UpdateSound()
    {
        if (m_playerController.IsShooting)
        {
            m_shootingInstance.getPlaybackState(out PLAYBACK_STATE playbackState);

            if (playbackState.Equals(PLAYBACK_STATE.STOPPED)) m_shootingInstance.start();
        }
        else
        {
            m_shootingInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
}