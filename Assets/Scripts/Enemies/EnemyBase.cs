using System;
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
        Fled = 2,
        Hitting = 3,
        Dead = 4
    }
    
    [Header("NavMesh Settings")]
    [SerializeField] protected NavMeshAgent m_agent;

    [Header("Character Settings")]
    [SerializeField] protected int m_health = 100;
    [SerializeField] protected int m_damage = 10;
    [SerializeField] protected float m_speed = 3.5f;
    
    [Header("Player Settings")]
    [SerializeField] protected PlayerCharacter m_player; // Player
     protected const string m_playerDetectionTag = "Player";
    
    [SerializeField] protected Animator m_animator;
    
    protected const string m_runningParameter = "IsRunning";
    protected const string m_hittingParameter = "IsHitting";
    protected const string m_fleeingParameter = "IsFleeing";
    
    [NonSerialized] protected State m_state = State.Idle;
    
    /* Direction :
     - 0 : Front
     - 1 : Right
     - 2 : Back
     - 2 : Left
     */
    protected int m_direction = 0;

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
        
        if (!m_player)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj)
            {
                m_player = playerObj.GetComponent<PlayerCharacter>();
            }
        }
    }
    
    protected virtual void Update()
    {
        //ComputeDirection();
        ComputeDirection2();
    }
    
    public void ReceiveDamages(int damage)
    {
        if (m_health - damage <= 0)
        {
            m_state = State.Dead;
            return;
        }
        m_health -= damage;
    }

    private void ComputeDirection()
    {
        float angle = 0f;
        angle = Vector3.Angle(transform.forward, m_player.transform.position - transform.position);

        if (angle >= 330f && angle <= 30f)
        {
            m_direction = 0;
        }
        else if (angle > 30f && angle <= 90f)
        {
            m_direction = 1;
        }
        else if (angle > 90f && angle <= 150f)
        {
            m_direction = 2;
        }
        else if (angle > 150f && angle <= 210)
        {
            m_direction = 3;
        }
        else if (angle > 210 && angle <= 270)
        {
            m_direction = 4;
        }
        else if (angle > 270 && angle <= 330)
        {
            m_direction = 5;
        }
    }

    private void ComputeDirection2()
    {
        Vector3 playerForward = m_player.transform.forward;
        playerForward.y = 0f;
        
        if (playerForward.sqrMagnitude < 0.001f) 
            return;
        
        Quaternion target = Quaternion.LookRotation(-playerForward);
        transform.rotation = target;
    }
    
    public int GetDirection()
    {
        return m_direction;
    }
    
    public State GetState()
    {
        return m_state;
    }
    
    public void SetTarget(PlayerCharacter target)
    {
        m_player = target;
    }
    
    protected void SetAgentMovingState(bool canMove)
    {
        if (canMove && m_agent.isStopped)
        {
            m_agent.isStopped = false;
        }
        else if (!canMove && !m_agent.isStopped)
        {
            m_agent.isStopped = true;
        }
    }
}
