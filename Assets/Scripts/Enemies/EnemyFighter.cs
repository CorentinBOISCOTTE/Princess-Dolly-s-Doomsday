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
    [SerializeField] private PlayerCharacter m_player; // Player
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
            m_agent.SetDestination(m_player.gameObject.transform.position);
        }
        else if (m_state == State.Dead)
        {
            // TODO : Change behavior 
            gameObject.SetActive(false);
        }
        else if (m_state == State.Hitting)
        {
            m_currentHitTimer += Time.deltaTime;
        }
    }

    public void SetTarget(PlayerCharacter target)
    {
        m_player = target;
    }

    public State GetState()
    {
        return m_state;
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
    }

    private void OnDetectionBoxExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Idle;
        }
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
        if (m_state == State.Hitting && m_currentHitTimer >= m_hitTimer)
        {
            m_player.TakeDamage(m_damage);
            m_currentHitTimer = 0f;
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