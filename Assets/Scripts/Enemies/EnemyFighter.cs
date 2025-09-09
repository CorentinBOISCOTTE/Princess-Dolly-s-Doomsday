using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class EnemyFighter : EnemyBase
{
    [Header("Hitting Settings")]
    [SerializeField] private float m_hitTimer = 5f;
    [SerializeField] private TriggerDispatcher m_hitBox;
    [SerializeField] private TriggerDispatcher m_detectionBox;
    [SerializeField] private TriggerDispatcher m_looseDetectionBox;
    [SerializeField] private Transform m_target; // Player
    [SerializeField] private string m_playerDetectionTag = "Player";
    
    private float m_currentHitTimer = 0f;
    protected override void Start() 
    {
        base.Start();

        m_hitBox.OnEnter += OnHitBoxEnter;
        m_hitBox.OnExit += OnHitBoxExit;
        m_hitBox.OnStay += OnHitBoxStay;
        
        m_detectionBox.OnEnter += OnDetectionBoxEnter;
        m_looseDetectionBox.OnExit += OnDetectionBoxExit;
    }
    void Update()
    {
        if (m_state == State.Idle)
        { 
            m_agent.isStopped = true;
        }
        else if (m_state == State.Running)
        {
            m_agent.SetDestination(m_target.position);
        }
        else if (m_state == State.Dead)
        {
            gameObject.SetActive(false);
        }
        else if (m_state == State.Hitting)
        {
            m_currentHitTimer += Time.deltaTime;
        }
    }

    public void SetTarget(Transform target)
    {
        m_target = target;
    }
    
    // Detection box 
    private void OnDetectionBoxEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            if (m_agent.isStopped)
            {
                m_agent.isStopped = false;
            }
            m_state = State.Running;
        }
        Debug.Log("Detection Box Enter");
    }
    
    private void OnDetectionBoxExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Idle;
        }
        Debug.Log("Detection Box Exit");
    }
    
    // Hit box for close combat
    private void OnHitBoxEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Hitting;
        }
    }

    private void OnHitBoxStay(Collider other)
    {
        PlayerCharacter player;
        if (m_state == State.Hitting && other.TryGetComponent<PlayerCharacter>(out player))
        {
            if (m_currentHitTimer >= m_hitTimer)
            {
                player.TakeDamage(m_damage);
                m_currentHitTimer = 0f;
                Debug.Log("Hit");
            }
        }
    }
    
    private void OnHitBoxExit(Collider other)
    {
        PlayerCharacter player;
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Running;
        }
    }
    
}
