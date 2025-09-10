using UnityEngine;

public class WeaponMachinegun : WeaponBase
{
    public override WeaponBase Clone(GameObject target)
    {
        WeaponMachinegun copy = target.AddComponent<WeaponMachinegun>();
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