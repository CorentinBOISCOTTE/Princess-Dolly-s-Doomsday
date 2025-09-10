using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private int m_maxLife = 100;
    [SerializeField] private List<WeaponBase> m_availableWeapons = new(4);
    [SerializeField] private WeaponBase EquippedWeapon;

    private int m_life = 0;

    public WeaponBase GetEquippedWeapon => EquippedWeapon;


    private void Start()
    {
        m_life = m_maxLife;
        EquippedWeapon = m_availableWeapons[0];
    }
    public void TakeDamage(int damage)
    {
        m_life -= damage;

        if (m_life <= 0)
            Die();
    }

    public void DealDamage(int damage)
    {
        
    }

    public void SwitchWeapon(int weapon)
    {
        EquippedWeapon = m_availableWeapons[weapon - 1];
    }

    public void AddWeapon(GameObject weapon)
    {
        WeaponBase weaponComponent = weapon.GetComponent<WeaponBase>();
        if (!weaponComponent)
            return;
        
        foreach (var w in m_availableWeapons)
        {
            if (w.GetType() == weaponComponent.GetType())
            {
                Debug.Log("Already have weapon");
                return;
            }
        }

        GameObject weaponChild = Instantiate(weapon, transform);
        WeaponBase weaponChildComponent = weaponChild.GetComponent<WeaponBase>();
        m_availableWeapons.Add(weaponChildComponent);
        EquippedWeapon = weaponChildComponent;
    }

    private void Die()
    {
        Debug.Log("Player Dead");
        gameObject.SetActive(false);
    }
}
