using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponRocketLauncher : WeaponBase
{
    public override void Shoot()
    {
        Debug.Log("RRRRRRRROCKET");
    }

    
    public override void Hit()
    {
        base.Hit();
    }

    
    public override void Reload()
    {
        base.Reload();
    }
}
