using System.Collections;
using System.Collections.Generic;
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

        if (IsReloading && CurrentReloadCoroutine != null)
        {
            StopCoroutine(CurrentReloadCoroutine);
            IsReloading = false;
            CanReload = true;
        }

        m_lastShootTime = Time.time;

        Ray ray = Cam.ScreenPointToRay(Input.mousePosition);
        
        Instantiate(m_rocketPrefab, ray.origin, Quaternion.LookRotation(ray.direction));
        
        m_rocketPrefab.GetComponent<Rocket>().SetDamage(defaultDamage);
        
        --CurrentAmmoCountInMagazine;
        
        Reload();
    }


    protected override void HandleHit(RaycastHit hitTarget, int damage)
    {
        
    }


    public override void Reload()
    {
        base.Reload();
    }
}
