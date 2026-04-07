using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    private static readonly int Weapon = Animator.StringToHash("Weapon");
    [SerializeField] private int m_maxLife = 100;
    [SerializeField] private List<WeaponBase> m_availableWeapons = new(4);
    [SerializeField] private WeaponBase EquippedWeapon;
    [SerializeField] private BoxCollider m_meleeDetectionBox;
    [SerializeField] private int m_meleeDamage = 10;
    [SerializeField] private PlayerController m_playerController;

    private GameManager m_gameManager;

    private GameManager GameMngr
    {
        get
        {
            if (!m_gameManager)
                m_gameManager = GameManager.Instance;
            
            return m_gameManager;
        }
    }

    public WeaponBase GetEquippedWeapon => EquippedWeapon;
    
    public int CurrentHealth { get; private set; }


    private void Awake()
    {
        HUD hud = FindFirstObjectByType<HUD>();
        if (hud)
            hud.SetPlayer(this);
    }
    
    
    private void Start()
    {
        CurrentHealth = m_maxLife;
    }
    
    
    public void TakeDamage(int damage)
    {
        CurrentHealth -= Mathf.Min(damage, 0);
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.playerHit, transform.position);

        if (CurrentHealth <= 0)
            Die();
    }

    public void DealDamage(int damage)
    {
        
    }

    public void Melee()
    {
        StartCoroutine(MeleeRoutine());
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.meleeSlash, transform.position);
        HashSet<GameObject> processed = new();
        Bounds bounds = m_meleeDetectionBox.bounds;
        Vector3 center = bounds.center;
        Vector3 halfExtents = bounds.extents;

        Collider[] colliders = Physics.OverlapBox(center, halfExtents);

        foreach (Collider cldr in colliders)
        {
            GameObject root = cldr.transform.root.gameObject;

            if (!processed.Add(root))
                return;

            if (!root.CompareTag("Enemy"))
                continue;
            
            root.GetComponent<EnemyBase>().ReceiveDamages(m_meleeDamage);
            AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.meleeHit, transform.position);
            Debug.Log("Found object: " + root.name);
        }
    }

    private IEnumerator MeleeRoutine()
    {
        WeaponBase equippedWeapon = EquippedWeapon;
        EquippedWeapon = null;
        m_playerController.GetAnimator.SetInteger(Weapon, 4);
        yield return new WaitForSeconds(0.517f);
        if (!equippedWeapon)
        {
            m_playerController.GetAnimator.SetInteger(Weapon, 5);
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
        
        if (!m_playerController.IsShooting && !EquippedWeapon.GetIsReloading)
        {
            EquippedWeapon = weaponChildComponent;
            m_playerController.EquipWeaponAnimation();
        }
    }
    
    
    public void AddHealth(int life)
    {
        CurrentHealth += life;
        if (CurrentHealth >= m_maxLife)
            CurrentHealth = m_maxLife;
    }
    
    
    public void AddAmmunitions(int ammoPercent)
    {
        if (!GetEquippedWeapon)
            return;
        
        GetEquippedWeapon.SetCurrentTotalAmmoCount(GetEquippedWeapon.TotalAmmoCount * ammoPercent / 100);
    }
    
    
    private void Die()
    {
        GameMngr.HandlePlayerDeath();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        gameObject.SetActive(false);
    }
}
