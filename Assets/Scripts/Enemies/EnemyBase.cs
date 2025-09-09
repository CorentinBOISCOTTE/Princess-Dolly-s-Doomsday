using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBase : MonoBehaviour
{
    public enum State
    {
        Idle = 0,
        Running = 1,
        Hitting = 2,
        Dead = 3
    }
    [Header("NavMesh Settings")]
    [SerializeField] protected NavMeshAgent m_agent;

    [Header("Character Settings")]
    [SerializeField] protected int m_health = 100;
    [SerializeField] protected int m_damage = 10;
    [SerializeField] protected float m_speed = 3.5f;
    
    [Header("State machine Settings")]
    [SerializeField] protected State m_state = State.Idle;

    protected virtual void Start()
    {
        if (!m_agent)
        {
            bool findComp = TryGetComponent<NavMeshAgent>(out m_agent);

            if (!findComp)
            {
                gameObject.AddComponent<NavMeshAgent>();
                TryGetComponent<NavMeshAgent>(out m_agent);
            }
            else
            {
                Debug.LogError("NavMeshComponent Cannot be found on " + gameObject.name + "ID : " + gameObject.GetInstanceID());
            }
        }
        
        m_agent.speed = m_speed;
    }
    
    protected virtual void ReceiveDamages(int damage)
    {
        if (m_health - damage <= 0)
        {
            m_state = State.Dead;
        }
    }
}
