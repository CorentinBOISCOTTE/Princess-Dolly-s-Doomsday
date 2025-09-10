using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponRocketLauncher : WeaponBase
{
    [SerializeField] private GameObject m_rocketPrefab;
    
    public override void Shoot()
    {
        Debug.Log("RRRRRRRROCKET");
        Ray ray = Camera.main!.ScreenPointToRay(Input.mousePosition);
        
        Instantiate(m_rocketPrefab, ray.origin, Quaternion.LookRotation(ray.direction));
        
        m_rocketPrefab.GetComponent<Rocket>().SetDamage(defaultDamage);
        
        Reload();
    }


    protected override void HandleHit(RaycastHit hitTarget, int damage)
    {
        
    }


    public override void Reload()
    {
        base.Reload();
    }
    
    public override WeaponBase Clone(GameObject target)
    {
        WeaponRocketLauncher copy = target.AddComponent<WeaponRocketLauncher>();
        copy.fireRate = fireRate;
        copy.maxReloadTime = maxReloadTime;
        copy.defaultDamage = defaultDamage;
        copy.damageMultiplier = damageMultiplier;
        copy.maxWeaponRange = maxWeaponRange;
        copy.magazineSize = magazineSize;
        copy.maxAmmoCount = maxAmmoCount;
        copy.defaultAmmoCount = defaultAmmoCount;
        copy.m_rocketPrefab = m_rocketPrefab;
        return copy;
    }
}
