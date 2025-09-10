using UnityEngine;

public class WeaponMachinegun : WeaponBase
{
    [SerializeField] private float m_recoilForce = 1.0f;
    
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
    
    public override void Shoot()
    {
        base.Shoot();
        
        
        PlayerController playerController = transform.root.gameObject.GetComponent<PlayerController>();
        Vector3 direction = (playerController.gameObject.transform.position - transform.position).normalized;
        Vector3 force = -transform.forward.normalized * m_recoilForce;
        playerController.AddVelocity(force);
    }
}