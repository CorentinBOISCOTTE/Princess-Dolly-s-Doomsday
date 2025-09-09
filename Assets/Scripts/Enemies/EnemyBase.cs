using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBase : MonoBehaviour
{
    public enum State
    {
        Idle = 0,
        Running = 1,
        Hitting = 2
    }
    
    [SerializeField] protected NavMeshAgent m_agent;

    [SerializeField] protected float m_health = 100f;
    [SerializeField] protected float m_damage = 10f;
    [SerializeField] protected float m_speed = 3.5f;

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
    
    protected virtual void ReceiveDamages(float damage)
    {
        m_health -= damage;
    }
}
