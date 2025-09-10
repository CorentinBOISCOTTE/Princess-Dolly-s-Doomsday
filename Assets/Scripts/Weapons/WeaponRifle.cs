using System.Collections;
using UnityEngine;

public class WeaponRifle : WeaponBase
{
    public WeaponRifle() { }

    protected WeaponRifle(WeaponRifle other) : base(other)
    {
        
    }

    public override WeaponBase Clone(GameObject target)
    {
        WeaponRifle copy = target.AddComponent<WeaponRifle>();
        copy.fireRate = fireRate;
        copy.maxReloadTime = maxReloadTime;
        copy.defaultDamage = defaultDamage;
        copy.damageMultiplier = damageMultiplier;
        copy.maxWeaponRange = maxWeaponRange;
        copy.magazineSize = magazineSize;
        copy.maxAmmoCount = maxAmmoCount;
        copy.defaultAmmoCount = defaultAmmoCount;
        return copy;
    }
}