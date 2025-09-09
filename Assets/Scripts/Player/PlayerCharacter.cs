using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private int m_maxLife;

    private int m_life = 0;

    private void Start()
    {
        m_life = m_maxLife;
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

    private void Die()
    {
        Debug.Log("Player Dead");
        gameObject.SetActive(false);
    }
}
