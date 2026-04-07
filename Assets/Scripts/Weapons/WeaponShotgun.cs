using System.Collections;
using UnityEngine;


public class WeaponShotgun : WeaponBase
{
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
        
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.shotgunShoot, transform.position);
        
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
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.shotgunReload, transform.position);
    }

    private new IEnumerator ReloadProcess()
    {
        IsReloading = true;
        CanReload = false;
        CanShoot = false;
        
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
                CanShoot = true;
        }
        
        IsReloading = false;
        CanReload = true;
    }
}
