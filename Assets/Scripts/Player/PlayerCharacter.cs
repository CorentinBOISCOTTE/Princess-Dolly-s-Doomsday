using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private int m_maxLife = 100;
    [SerializeField] private WeaponBase[] m_availableWeapons;
    [SerializeField] private WeaponBase m_equipedWeapon;

    private int m_life = 0;


    public WeaponBase GetEquipedWeapon => m_equipedWeapon;


    public void TakeDamage(int damage)
    {
        m_life -= damage;

        if (m_life <= 0)
            Die();
    }

    public void DealDamage(int damage)
    {
        
    }

    private void Die()
    {
        
    }
}
