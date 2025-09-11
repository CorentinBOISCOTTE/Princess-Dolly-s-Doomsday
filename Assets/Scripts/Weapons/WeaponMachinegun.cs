using UnityEngine;

public class WeaponMachinegun : WeaponBase
{
    [SerializeField] private float m_recoilForce = 1.0f;
    
    public override void Shoot()
    {
        base.Shoot();

        if (!CanShoot)
            return;
            
        PlayerController playerController = transform.root.gameObject.GetComponent<PlayerController>();
        Vector3 force = -Cam.transform.forward.normalized * m_recoilForce;
        playerController.AddVelocity(force);
    }
}