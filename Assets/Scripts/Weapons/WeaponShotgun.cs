using System.Collections;
using FMOD.Studio;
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
        Vector3 startPoint = ray.origin;
        Vector3 endPoint = startPoint + ray.direction * maxWeaponRange;
        
        if (Physics.Raycast(ray, out RaycastHit hit, maxWeaponRange, m_hitLayers))
        {
            endPoint = hit.point;
            HandleHit(hit, defaultDamage);
        }
        
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.shotgunShoot, transform.position);
        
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
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.shotgunReload, transform.position);
    }

    private IEnumerator ReloadProcess()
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
