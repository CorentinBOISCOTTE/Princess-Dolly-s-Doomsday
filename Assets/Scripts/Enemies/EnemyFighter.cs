using System;
using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyFighter : EnemyBase
{
    [Header("Behaviour Settings")]
    [SerializeField] private float m_hitTimer = 5f;
    [SerializeField] private TriggerDispatcher m_hitBox;
    [SerializeField] private TriggerDispatcher m_detectionBox;
    [SerializeField] private TriggerDispatcher m_looseDetectionBox;
    
    private EventInstance m_enemyAttackSound;

    private float m_currentHitTimer = 0f;

    protected override void Start()
    {
        base.Start();

        m_hitBox.OnEnter += OnHitBoxEnter;
        m_hitBox.OnExit += OnHitBoxExit;

        m_detectionBox.OnEnter += OnDetectionBoxEnter;
        m_looseDetectionBox.OnExit += OnDetectionBoxExit;
        
        m_enemyAttackSound = AudioManager.Instance.CreateEventInstance(FMODEvents.Instance.enemyAttack);
    }
    
    protected void OnDestroy()
    {
        m_hitBox.OnEnter -= OnHitBoxEnter;
        m_hitBox.OnExit -= OnHitBoxExit;

        m_detectionBox.OnEnter -= OnDetectionBoxEnter;
        m_looseDetectionBox.OnExit -= OnDetectionBoxExit;
    }

    protected override void Update()
    {
        base.Update();

        if (m_state == State.Idle)
        {
            SetAgentMovingState(false);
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
            if (m_state == State.Hitting && m_currentHitTimer >= m_hitTimer)
            {
                m_player.TakeDamage(m_damage);
                m_currentHitTimer = 0f;
            }
        }

        UpdateSound();
    }

    // Detection box 
    private void OnDetectionBoxEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            SetAgentMovingState(true);

            m_state = State.Running;
            m_animator.SetBool(m_runningParameter, true);
        }
    }

    private void OnDetectionBoxExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Idle;
            m_animator.SetBool(m_runningParameter, false);
        }
    }

    // Hit box for close combat
    private void OnHitBoxEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Hitting;
            m_animator.SetBool(m_runningParameter, false);
            m_animator.SetBool(m_hittingParameter, true);
        }
    }

    private void OnHitBoxExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Running;
            m_animator.SetBool(m_hittingParameter, false);
            m_animator.SetBool(m_runningParameter, true);
        }
    }

    private void UpdateSound()
    {
        if (m_state == State.Hitting)
        {

            PLAYBACK_STATE playbackState;
            m_enemyAttackSound.getPlaybackState(out playbackState);

            if (playbackState.Equals(PLAYBACK_STATE.STOPPED))
            {
                m_enemyAttackSound.start();
            }
        }
        else
        {
            m_enemyAttackSound.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
}