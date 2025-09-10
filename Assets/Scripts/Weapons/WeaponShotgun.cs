using System.Collections;
using UnityEngine;


public class WeaponShotgun : WeaponBase
{
    private bool m_shotgun_isReloading = false;
    private bool m_shotgun_canShoot = true;
    private bool m_shotgun_canReload = true;
    
    private Coroutine m_shotgun_currentReloadCoroutine = null;


    public override void Reload()
    {
        if (!m_shotgun_canReload || CurrentAmmoCountInMagazine >= magazineSize || CurrentTotalAmmoCount <= 0)
            return;

        if (m_shotgun_isReloading && m_shotgun_currentReloadCoroutine != null)
        {
            StopCoroutine(m_shotgun_currentReloadCoroutine);
            m_shotgun_isReloading = false;
            m_shotgun_canReload = true;
        }

        m_shotgun_currentReloadCoroutine = StartCoroutine(ReloadProcess());
    }

    private IEnumerator ReloadProcess()
    {
        m_shotgun_isReloading = true;
        m_shotgun_canReload = false;
        m_shotgun_canShoot = false;
        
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
                m_shotgun_canShoot = true;
        }
        
        m_shotgun_isReloading = false;
        m_shotgun_canReload = true;
    }
    
}
