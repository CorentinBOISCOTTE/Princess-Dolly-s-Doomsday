using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private int m_maxLife = 100;
    [SerializeField] private List<WeaponBase> m_availableWeapons = new(4);
    [SerializeField] private WeaponBase EquippedWeapon;
    [SerializeField] private BoxCollider m_meleeDetectionBox;
    [SerializeField] private int m_meleeDamage = 10;
    [SerializeField] private PlayerController m_playerController;

    private int m_life = 0;
    
    private GameManager mGameManager;

    private GameManager m_gameManager
    {
        get
        {
            if (!mGameManager)
                mGameManager = GameManager.Instance;
            return mGameManager;
        }
    }

    public WeaponBase GetEquippedWeapon => EquippedWeapon;
    
    public int CurrentHealth
    {
        get => m_life;
    }

    private void Start()
    {
        m_life = m_maxLife;
    }
    public void TakeDamage(int damage)
    {
        m_life -= damage;
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.playerHit, transform.position);

        if (m_life <= 0)
            Die();
    }

    public void DealDamage(int damage)
    {
        
    }

    public void Melee()
    {
        StartCoroutine(MeleeRoutine());
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.meleeSlash, transform.position);
        HashSet<GameObject> processed = new HashSet<GameObject>();
        Bounds bounds = m_meleeDetectionBox.bounds;
        Vector3 center = bounds.center;
        Vector3 halfExtents = bounds.extents;

        Collider[] colliders = Physics.OverlapBox(center, halfExtents);

        foreach (Collider collider in colliders)
        {
            GameObject root = collider.transform.root.gameObject;

            if (!processed.Add(root))
                return;
            
            else if (root.CompareTag("Enemy"))
            {
                root.GetComponent<EnemyBase>().ReceiveDamages(m_meleeDamage);
                AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.meleeHit, transform.position);
                Debug.Log("Found object: " + root.name);
            }
        }
    }

    private IEnumerator MeleeRoutine()
    {
        WeaponBase equippedWeapon = EquippedWeapon;
        EquippedWeapon = null;
        m_playerController.GetAnimator.SetInteger("Weapon", 4);
        yield return new WaitForSeconds(0.517f);
        if (!equippedWeapon)
        {
            m_playerController.GetAnimator.SetInteger("Weapon", 5);
        }
        else
        {
            EquippedWeapon = equippedWeapon;
            m_playerController.EquipWeaponAnimation();
        }
    }

    public void SwitchWeapon(int weapon)
    {
        if (weapon > m_availableWeapons.Count)
            return;
        EquippedWeapon = m_availableWeapons[weapon - 1];
    }

    public void AddWeapon(GameObject weapon)
    {
        WeaponBase weaponComponent = weapon.GetComponent<WeaponBase>();
        if (!weaponComponent)
            return;
        
        foreach (WeaponBase w in m_availableWeapons)
        {
            if (w.GetType() != weaponComponent.GetType())
                continue;
            
            Debug.Log("Already have weapon");
            return;
        }

        GameObject weaponChild = Instantiate(weapon, transform);
        WeaponBase weaponChildComponent = weaponChild.GetComponent<WeaponBase>();
        m_availableWeapons.Add(weaponChildComponent);
        
        if (!EquippedWeapon)
        {
            EquippedWeapon = weaponChildComponent;
            m_playerController.EquipWeaponAnimation();
            return;
        }
        
        if (!m_playerController.GetIsShooting && !EquippedWeapon.GetIsReloading)
        {
            EquippedWeapon = weaponChildComponent;
            m_playerController.EquipWeaponAnimation();
        }
    }
    
    public void AddHealth(int life)
    {
        m_life += life;
        if (m_life >= m_maxLife)
            m_life = m_maxLife;
    }
    
    public void AddAmmunitions(int pourcentageAmmuntion)
    {
        if (!GetEquippedWeapon)
            return;
        GetEquippedWeapon.SetCurrentTotalAmmoCount((GetEquippedWeapon.TotalAmmoCount * pourcentageAmmuntion) / 100);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    private void Die()
    {
        Debug.Log("Player Dead");
        m_gameManager.HandlePlayerDeath();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        gameObject.SetActive(false);
    }
}
