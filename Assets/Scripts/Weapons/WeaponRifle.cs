using UnityEngine;

public class WeaponRifle : WeaponBase
{

    public override void Shoot()
    {
        base.Shoot();
    }


    protected override void HandleHit(RaycastHit hitTarget, int damage)
    {
        base.HandleHit(hitTarget, damage);
    }


    public override void Reload()
    {
        base.Reload();
    }
}
