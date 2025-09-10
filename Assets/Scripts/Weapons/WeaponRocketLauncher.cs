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
    }


    protected override void HandleHit(RaycastHit hitTarget, int damage)
    {
        base.HandleHit(hitTarget, damage);
    }


    public override void Reload()
    {
        
    }
}
