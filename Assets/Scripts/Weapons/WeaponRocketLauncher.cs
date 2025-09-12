using UnityEngine;

public class WeaponRocketLauncher : WeaponBase
{
    [SerializeField] private GameObject m_rocketPrefab;
    
    
    public override void Shoot()
    {
        if (CurrentTotalAmmoCount <= 0 || CurrentAmmoCountInMagazine <= 0)
            CanShoot = false;
        
        if (!CanShoot)
            return;

        if (Time.time - m_lastShootTime < fireRate)
            return;

        m_lastShootTime = Time.time;

        Ray ray = Cam.ScreenPointToRay(Input.mousePosition);
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.rocketShoot, transform.position);
        
        GameObject rocket = Instantiate(m_rocketPrefab, ray.origin, Quaternion.LookRotation(ray.direction));
        Debug.Log("ROCKET MAN");
        
        rocket.GetComponent<Rocket>().SetDamage(defaultDamage);
        
        --CurrentAmmoCountInMagazine;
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
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.rocketShoot, transform.position);
    }

    protected override void HandleHit(RaycastHit hitTarget, int damage)
    {
        
    }
}
